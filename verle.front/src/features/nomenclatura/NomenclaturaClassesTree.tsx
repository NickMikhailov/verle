import React, { useEffect, useRef, useState } from 'react';
import { Tree, Spin, Dropdown, type InputRef, Input, type TreeProps } from 'antd';
import { useCreateNomenclaturaClassMutation, useDeleteNomenclaturaClassMutation, useGetNomenclaturaClassesQuery, useUpdateNomenclaturaClassMutation } from '../../store/api';
import { buildNomenclaturaClassesTree, type NomenclaturaNode } from '../../types/NomenclaturaClass';
import modal from 'antd/es/modal';

const removeNode = (nodes: NomenclaturaNode[], id: number): NomenclaturaNode[] => {
  return nodes
    .filter((node) => node.id !== id)
    .map((node) =>
      node.children
        ? { ...node, children: removeNode(node.children, id) }
        : node
    );
};

const isDescendant = (parent: NomenclaturaNode, childId: number): boolean => {
  if (!parent.children) return false;
  return parent.children.some(
    (c) => c.id === childId || isDescendant(c, childId)
  );
};

const updateNodeName = (
  nodes: NomenclaturaNode[],
  id: number,
  name: string
): NomenclaturaNode[] => {
  return nodes.map((node) => {
    if (node.id === id) {
      return { ...node, name: name };
    }
    if (node.children) {
      return { ...node, children: updateNodeName(node.children, id, name) };
    }
    return node;
  });
};

const findNode = (
  nodes: NomenclaturaNode[],
  id: number
): NomenclaturaNode | undefined => {
  for (const node of nodes) {
    if (node.id === id) return node;
    if (node.children) {
      const found = findNode(node.children, id);
      if (found) return found;
    }
  }
  return undefined;
};

const insertNodeAsChild = (
  nodes: NomenclaturaNode[],
  parentId: number,
  child: NomenclaturaNode
): NomenclaturaNode[] => {
  return nodes.map((node) => {
    if (node.id === parentId) {
      return {
        ...node,
        children: [...(node.children ?? []), child],
        isLeaf: false,
      };
    }
    if (node.children) {
      return { ...node, children: insertNodeAsChild(node.children, parentId, child) };
    }
    return node;
  });
};

const findParent = (
  nodes: NomenclaturaNode[],
  childId: number,
  parent: NomenclaturaNode | null = null
): { found: boolean; parent: NomenclaturaNode | null } => {
  for (const node of nodes) {
    if (node.id === childId) return { found: true, parent };
    if (node.children) {
      const res = findParent(node.children, childId, node);
      if (res.found) return res;
    }
  }
  return { found: false, parent: null };
};

interface NomenclaturaClassesTreeProps extends Omit<TreeProps<NomenclaturaNode>, 'treeData'> {
  allowEdit?: boolean,
}

const NomenclaturaClassesTree = (props: NomenclaturaClassesTreeProps) => {
  const { defaultExpandedKeys: propsExpandedKeys, titleRender: propsTitleRender, allowEdit, ...rest } = props;

  const { data, isLoading } = useGetNomenclaturaClassesQuery();
  const [createNomenclaturaClass] = useCreateNomenclaturaClassMutation();
  const [updateNomenclaturaClass] = useUpdateNomenclaturaClassMutation();

  const [treeData, setTreeData] = useState<NomenclaturaNode[]>(data ? buildNomenclaturaClassesTree(data) : []);

  useEffect(() => {
    if (data) {
      setTreeData(buildNomenclaturaClassesTree(data));
    }
  }, [data]);

  const [editingId, setEditingId] = useState<number | undefined>(undefined);
  const inputRef = useRef<InputRef>(null);

  const defaultExpandedKeys = propsExpandedKeys ?? data?.filter((x) => x.parentId === null).map((x) => x.id.toString()) ?? [];

  const dragKeyRef = useRef<number | null>(null);
  const [hoverKey, setHoverKey] = useState<number | null>(null);

  const isInCenterArea = (e: React.DragEvent<HTMLElement>) => {
    const rect = e.currentTarget.getBoundingClientRect();
    const y = e.clientY - rect.top;
    const threshold = rect.height * 0.25;
    return y > threshold && y < rect.height - threshold;
  };

  const handleDragStart = (key: number) => (e: React.DragEvent<HTMLElement>) => {
    dragKeyRef.current = key;
    e.dataTransfer.effectAllowed = 'move';
    e.currentTarget.classList.add('dragging-node');
  };

  const handleDragEnd = (e: React.DragEvent<HTMLElement>) => {
    e.currentTarget.classList.remove('dragging-node');
    dragKeyRef.current = null;
    setHoverKey(null);
  };

  const handleDragOver = (key: number) => (e: React.DragEvent<HTMLElement>) => {
    if (dragKeyRef.current === key) return;

    if (isInCenterArea(e)) {
      e.preventDefault();
      e.dataTransfer.dropEffect = 'move';
      setHoverKey(key);
    } else {
      setHoverKey(null);
    }
  };

  const handleDragLeave = (key: number) => (e: React.DragEvent<HTMLElement>) => {
    if (!e.currentTarget.contains(e.relatedTarget as Node)) {
      setHoverKey(prev => (prev === key ? null : prev));
    }
  };

  const handleDrop = (targetId: number) => (e: React.DragEvent<HTMLElement>) => {

    const normalizeNode = (
      nodes: NomenclaturaNode[],
      id: number
    ): NomenclaturaNode[] => {
      return nodes.map((node) => {
        if (node.id === id) {
          if (!node.children || node.children.length === 0) {
            const { children: _removed, ...rest } = node;
            return { ...rest, isLeaf: true };
          }
          return { ...node, isLeaf: false };
        }
        if (node.children) {
          return { ...node, children: normalizeNode(node.children, id) };
        }
        return node;
      });
    };

    e.preventDefault();
    const sourceId = dragKeyRef.current;
    if (sourceId == null || sourceId === targetId) return;

    setTreeData((prev) => {
      const sourceNode = findNode(prev, sourceId);
      if (!sourceNode) return prev;
      if (isDescendant(sourceNode, targetId)) return prev; // защита от цикла

      const { found, parent } = findParent(prev, sourceId);
      if (!found) return prev;

      updateNomenclaturaClass({ ...sourceNode, parentId: targetId })
      const withoutSource = removeNode(prev, sourceId);
      const inserted = insertNodeAsChild(withoutSource, targetId, { ...sourceNode });

      return parent ? normalizeNode(inserted, parent.id) : inserted;
    });

    dragKeyRef.current = null;
    setHoverKey(null);
  };

  const [ deleteNomehclaturaClass ] = useDeleteNomenclaturaClassMutation();

  const showConfirmDelete = (id: number) => {
    modal.confirm({
      title: 'Подтвердите удаление',
      content: 'Класс номенклатуры будет удален, продолжить?',
      onOk: () => deleteNomehclaturaClass(id).then(() => {
        setTreeData(removeNode(treeData, id));
      }),
    });
  };

  const titleRender = (nodeData: NomenclaturaNode) => {
    const id = nodeData.id;
    const isHovered = hoverKey === id;
    return (
      <Dropdown
        menu={{
          items: [
            {
              key: 'add', label: 'Добавить', onClick: async () => {
                const result = await createNomenclaturaClass({ name: 'Новая группа', parentId: nodeData.id });
                if (result.data) {
                  setTreeData(prev => insertNodeAsChild(prev, nodeData.id, {
                    id: result.data.id,
                    key: result.data.id,
                    name: result.data.name,
                  }));
                }
              }
            },
            {
              key: 'edit', label: 'Переименовать', onClick: () => setEditingId(nodeData.id),
            },
            { key: 'delete', label: 'Удалить', onClick: () => showConfirmDelete(nodeData.id) },
          ],
        }}
        trigger={['contextMenu']}
      >
        <div
          draggable
          onDragStart={handleDragStart(id)}
          onDragEnd={handleDragEnd}
          onDragOver={handleDragOver(id)}
          onDragLeave={handleDragLeave(id)}
          onDrop={handleDrop(id)}
          style={{
            display: 'inline-block',
            width: '100%',
            padding: '2px 4px',
            borderRadius: 4,
            backgroundColor: isHovered ? 'rgba(24, 144, 255, 0.15)' : undefined,
            outline: isHovered ? '1px solid #1890ff' : undefined,
          }}
        >
          {editingId !== nodeData.id
            ? propsTitleRender?.(nodeData) ?? (nodeData.name as React.ReactNode)
            : (
              <Input
                onKeyDown={e => e.stopPropagation()}
                onMouseMove={e => e.stopPropagation()}
                ref={inputRef}
                defaultValue={nodeData.name}
                onPressEnter={() => {
                  const newName = inputRef.current?.input?.value ?? nodeData.name;
                  updateNomenclaturaClass({ id: editingId, name: newName })
                    .then((updated) => {
                      if (updated.data) {
                        setTreeData((prev) =>
                          updateNodeName(prev, editingId, updated.data.name)
                        );
                      }
                      setEditingId(undefined);
                    });
                }}
              />
            )
          }
        </div>
      </Dropdown>
    );
  };

  return isLoading ? <Spin /> : !data ? <div>Ошибка получения классов номенклатуры</div> : (
    <Tree
      defaultExpandedKeys={defaultExpandedKeys}
      treeData={treeData}
      titleRender={titleRender}
    />
  );
};

export default NomenclaturaClassesTree;
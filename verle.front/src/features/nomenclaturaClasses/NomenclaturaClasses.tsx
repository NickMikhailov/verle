import React, { useEffect, useRef, useState, type Key } from 'react';
import { Tree, Spin, Dropdown, type InputRef, Input } from 'antd';
import type { DataNode } from 'antd/es/tree';
import { useCreateNomenclaturaClassMutation, useGetNomenclaturaClassesQuery, useUpdateNomenclaturaClassMutation } from '../../store/api';
import { buildTree } from '../../types/NomenclaturaClass';

interface NomenclaturaClass {
  id: number | string;
  parentId: number | string | null;
  // ... остальные поля
  [key: string]: unknown;
}

interface TreeDataNode extends DataNode {
  key: Key;
  pos?: string;
  children?: TreeDataNode[];
}

const removeNode = (nodes: TreeDataNode[], key: React.Key): TreeDataNode[] => {
  return nodes
    .filter((node) => node.key !== key)
    .map((node) =>
      node.children
        ? { ...node, children: removeNode(node.children, key) }
        : node
    );
};

const isDescendant = (parent: TreeDataNode, childKey: React.Key): boolean => {
  if (!parent.children) return false;
  return parent.children.some(
    (c) => c.key === childKey || isDescendant(c, childKey)
  );
};

const updateNodeTitle = (
  nodes: TreeDataNode[],
  key: React.Key,
  title: React.ReactNode
): TreeDataNode[] => {
  return nodes.map((node) => {
    if (node.key === key) {
      return { ...node, title };
    }
    if (node.children) {
      return { ...node, children: updateNodeTitle(node.children, key, title) };
    }
    return node;
  });
};

const findNode = (
  nodes: TreeDataNode[],
  key: React.Key
): TreeDataNode | undefined => {
  for (const node of nodes) {
    if (node.key === key) return node;
    if (node.children) {
      const found = findNode(node.children, key);
      if (found) return found;
    }
  }
  return undefined;
};

const insertNodeAsChild = (
  nodes: TreeDataNode[],
  parentKey: React.Key,
  child: TreeDataNode
): TreeDataNode[] => {
  return nodes.map((node) => {
    if (node.key === parentKey) {
      return {
        ...node,
        children: [...(node.children ?? []), child],
        isLeaf: false,
      };
    }
    if (node.children) {
      return { ...node, children: insertNodeAsChild(node.children, parentKey, child) };
    }
    return node;
  });
};

const findParent = (
  nodes: TreeDataNode[],
  childKey: React.Key,
  parent: TreeDataNode | null = null
): { found: boolean; parent: TreeDataNode | null } => {
  for (const node of nodes) {
    if (node.key === childKey) return { found: true, parent };
    if (node.children) {
      const res = findParent(node.children, childKey, node);
      if (res.found) return res;
    }
  }
  return { found: false, parent: null };
};

const NomenclaturaClasses: React.FC = () => {
  const { data, isLoading } = useGetNomenclaturaClassesQuery();
  const [createNomenclaturaClass] = useCreateNomenclaturaClassMutation();
  const [updateNomenclaturaClass] = useUpdateNomenclaturaClassMutation();

  const [treeData, setTreeData] = useState<TreeDataNode[]>(data ? buildTree(data) : []);

  useEffect(() => {
    if (data) {
      setTreeData(buildTree(data));
    }
  }, [data]);

  const [editingId, setEditingId] = useState(0);
  const inputRef = useRef<InputRef>(null);

  const defaultExpandedKeys = data?.filter((x) => x.parentId === null).map((x) => x.id.toString()) ?? [];

  const dragKeyRef = useRef<React.Key | null>(null);
  const [hoverKey, setHoverKey] = useState<React.Key | null>(null);

  const isInCenterArea = (e: React.DragEvent<HTMLElement>) => {
    const rect = e.currentTarget.getBoundingClientRect();
    const y = e.clientY - rect.top;
    const threshold = rect.height * 0.25;
    return y > threshold && y < rect.height - threshold;
  };

  const handleDragStart = (key: React.Key) => (e: React.DragEvent<HTMLElement>) => {
    dragKeyRef.current = key;
    e.dataTransfer.effectAllowed = 'move';
    e.currentTarget.classList.add('dragging-node');
  };

  const handleDragEnd = (e: React.DragEvent<HTMLElement>) => {
    e.currentTarget.classList.remove('dragging-node');
    dragKeyRef.current = null;
    setHoverKey(null);
  };

  const handleDragOver = (key: React.Key) => (e: React.DragEvent<HTMLElement>) => {
    if (dragKeyRef.current === key) return;

    if (isInCenterArea(e)) {
      e.preventDefault();
      e.dataTransfer.dropEffect = 'move';
      setHoverKey(key);
    } else {
      setHoverKey(null);
    }
  };

  const handleDragLeave = (key: React.Key) => (e: React.DragEvent<HTMLElement>) => {
    if (!e.currentTarget.contains(e.relatedTarget as Node)) {
      setHoverKey(prev => (prev === key ? null : prev));
    }
  };

  const handleDrop = (targetKey: React.Key) => (e: React.DragEvent<HTMLElement>) => {
    const normalizeNode = (
      nodes: TreeDataNode[],
      key: React.Key
    ): TreeDataNode[] => {
      return nodes.map((node) => {
        if (node.key === key) {
          if (!node.children || node.children.length === 0) {
            const { children: _removed, ...rest } = node;
            return { ...rest, isLeaf: true };
          }
          return { ...node, isLeaf: false };
        }
        if (node.children) {
          return { ...node, children: normalizeNode(node.children, key) };
        }
        return node;
      });
    };
    e.preventDefault();
    const sourceKey = dragKeyRef.current;
    if (sourceKey == null || sourceKey === targetKey) return;

    setTreeData((prev) => {
      const sourceNode = findNode(prev, sourceKey);
      if (!sourceNode) return prev;
      if (isDescendant(sourceNode, targetKey)) return prev; // защита от цикла

      const { found, parent } = findParent(prev, sourceKey);
      if (!found) return prev;

      const withoutSource = removeNode(prev, sourceKey);
      const inserted = insertNodeAsChild(withoutSource, targetKey, { ...sourceNode });

      return parent ? normalizeNode(inserted, parent.key) : inserted;
    });

    dragKeyRef.current = null;
    setHoverKey(null);
  };

  const titleRender = (nodeData: DataNode) => {
    const key = nodeData.key;
    const isHovered = hoverKey === key;
    return (
      <Dropdown
        menu={{
          items: [
            {
              key: 'add', label: 'Добавить', onClick: async () => {
                const result = await createNomenclaturaClass({ name: 'Новая группа', parentId: Number(nodeData.key) });
                if (result.data) {
                  setTreeData(prev => insertNodeAsChild(prev, nodeData.key, {
                    key: Number(result.data.id),
                    title: result.data.name,
                  }));
                }
              }
            },
            {
              key: 'edit', label: 'Изменить название', onClick: () => setEditingId(nodeData.key as number),
            },
            { key: 'delete', label: 'Удалить' },
          ],
        }}
        trigger={['contextMenu']}
      >
        <div
          draggable
          onDragStart={handleDragStart(key)}
          onDragEnd={handleDragEnd}
          onDragOver={handleDragOver(key)}
          onDragLeave={handleDragLeave(key)}
          onDrop={handleDrop(key)}
          style={{
            display: 'inline-block',
            width: '100%',
            padding: '2px 4px',
            borderRadius: 4,
            backgroundColor: isHovered ? 'rgba(24, 144, 255, 0.15)' : undefined,
            outline: isHovered ? '1px solid #1890ff' : undefined,
          }}
        >
          {editingId !== nodeData.key
            ? nodeData.title as React.ReactNode
            : (
              <Input
                onKeyDown={e => e.stopPropagation()}
                onMouseMove={e => e.stopPropagation()}
                ref={inputRef}
                defaultValue={nodeData.title?.toString() ?? ''}
                onPressEnter={() => {
                  const newName = inputRef.current?.input?.value ?? nodeData.title?.toString() ?? '';
                  updateNomenclaturaClass({ id: editingId, name: newName })
                    .then((updated) => {
                      if (updated.data) {
                        setTreeData((prev) =>
                          updateNodeTitle(prev, editingId, updated.data.name)
                        );
                      }
                      setEditingId(0);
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

export default NomenclaturaClasses;
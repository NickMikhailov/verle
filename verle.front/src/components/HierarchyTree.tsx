import React, { useEffect, useRef, useState } from 'react';
import { Tree, Spin, Dropdown, type InputRef, Input, type TreeProps } from 'antd';
import modal from 'antd/es/modal';
import { buildHierarchyTree, type HierarchyNode } from '../types/Hierarchy';
import type { Hierarchy } from '../types/shared.types';
import type {
  TypedUseMutationResult,
  TypedUseQueryHookResult,
  TypedMutationTrigger
} from '@reduxjs/toolkit/query/react';
import type { BaseQueryFn } from '@reduxjs/toolkit/query';

const removeNode = (nodes: HierarchyNode[], id: number): HierarchyNode[] => {
  return nodes
    .filter((node) => node.id !== id)
    .map((node) =>
      node.children
        ? { ...node, children: removeNode(node.children, id) }
        : node
    );
};

const isDescendant = (parent: HierarchyNode, childId: number): boolean => {
  if (!parent.children) return false;
  return parent.children.some(
    (c) => c.id === childId || isDescendant(c, childId)
  );
};

const updateNodeName = (
  nodes: HierarchyNode[],
  id: number,
  name: string
): HierarchyNode[] => {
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
  nodes: HierarchyNode[],
  id: number
): HierarchyNode | undefined => {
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
  nodes: HierarchyNode[],
  parentId: number,
  child: HierarchyNode
): HierarchyNode[] => {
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
  nodes: HierarchyNode[],
  childId: number,
  parent: HierarchyNode | null = null
): { found: boolean; parent: HierarchyNode | null } => {
  for (const node of nodes) {
    if (node.id === childId) return { found: true, parent };
    if (node.children) {
      const res = findParent(node.children, childId, node);
      if (res.found) return res;
    }
  }
  return { found: false, parent: null };
};

// Базовый тип для baseQuery (подставьте свой, если известен)
type BaseQuery = BaseQueryFn;

export interface HierarchyTreeProps
  extends Omit<TreeProps<HierarchyNode>, 'treeData'> {

  getData: TypedUseQueryHookResult<Hierarchy[], void, BaseQuery>;

  // Кортеж: [функция-триггер, объект состояния]
  create?: readonly [
    TypedMutationTrigger<Hierarchy, Omit<Hierarchy, 'id'>, BaseQuery>,
    TypedUseMutationResult<Hierarchy, Omit<Hierarchy, 'id'>, BaseQuery>
  ];

  update?: readonly [
    TypedMutationTrigger<Hierarchy, Hierarchy, BaseQuery>,
    TypedUseMutationResult<Hierarchy, Hierarchy, BaseQuery>
  ];

  delete?: readonly [
    TypedMutationTrigger<Hierarchy, number, BaseQuery>,
    TypedUseMutationResult<Hierarchy, number, BaseQuery>
  ];

  allowEdit?: boolean;
}

const NomenclaturaClassesTree = (props: HierarchyTreeProps) => {
  const { defaultExpandedKeys: propsExpandedKeys, titleRender: propsTitleRender, allowEdit, ...rest } = props;

  const { data, isLoading } = props.getData;
  const [ cre ] = props.create ?? [];
  const [ upd ] = props.update ?? [];
  const [ del ] = props.delete ?? [];

  const [treeData, setTreeData] = useState<HierarchyNode[]>(data ? buildHierarchyTree(data) : []);

  useEffect(() => {
    if (data) {
      setTreeData(buildHierarchyTree(data));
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
      nodes: HierarchyNode[],
      id: number
    ): HierarchyNode[] => {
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

      upd?.({ ...sourceNode, parentId: targetId })
      const withoutSource = removeNode(prev, sourceId);
      const inserted = insertNodeAsChild(withoutSource, targetId, { ...sourceNode });

      return parent ? normalizeNode(inserted, parent.id) : inserted;
    });

    dragKeyRef.current = null;
    setHoverKey(null);
  };

  const showConfirmDelete = (id: number) => {
    modal.confirm({
      title: 'Подтвердите удаление',
      content: 'Класс номенклатуры будет удален, продолжить?',
      onOk: () => del?.(id).then(() => {
        setTreeData(removeNode(treeData, id));
      }),
    });
  };

  const titleRender = (nodeData: HierarchyNode) => {
    const id = nodeData.id;
    const isHovered = hoverKey === id;
    return (
      <Dropdown
        menu={{
          items: [
            {
              key: 'add',
              label: 'Добавить',
              onClick: async () => {
                cre?.({ name: 'Новая группа', parentId: nodeData.id === 0 ? undefined : nodeData.id }).then(data => {
                  if (data.data) {
                    setTreeData(prev => insertNodeAsChild(prev, nodeData.id, {
                      id: data.data.id,
                      key: data.data.id,
                      name: data.data.name,
                    }));
                  }
                });
              },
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
                  const eid = editingId!;
                  upd?.({ id: eid, name: newName })
                    .then((updated) => {
                      if (updated.data) {
                        setTreeData((prev) =>
                          updateNodeName(prev, eid, updated.data.name)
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
      {...rest}
      defaultExpandedKeys={defaultExpandedKeys}
      treeData={treeData}
      titleRender={titleRender}
    />
  );
};

export default NomenclaturaClassesTree;
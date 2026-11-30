import type { DataNode } from 'antd/es/tree';
import type { Hierarchy } from './shared.types';

export interface HierarchyNode extends DataNode, Hierarchy {
  children?: HierarchyNode[];
};

export function buildHierarchyTree(data: Hierarchy[]): HierarchyNode[] {
  const map = new Map<number, HierarchyNode & { children?: HierarchyNode[] }>();
  const root: HierarchyNode = {
    id: 0,
    key: 0,
    name: 'Все',
    children: [],
  };

  for (const item of data) {
    map.set(item.id, {
      name: item.name,
      id: item.id,
      key: item.id,
      children: [],
    });
  }

  for (const item of data) {
    const node = map.get(item.id)!;
    if (item.parentId != null && map.has(item.parentId)) {
      map.get(item.parentId)!.children!.push(node);
    } else {
      root.children!.push(node);
    }
  }

  for (const node of map.values()) {
    if (node.children && node.children.length === 0) {
      delete node.children;
    }
  }

  return [root];
}
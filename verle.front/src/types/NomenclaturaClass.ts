import type { TreeDataNode } from "antd";

export interface NomenclaturaClass {
  id: number;
  parentId?: number;
  name: string;
}

export function buildTree(data: NomenclaturaClass[]): TreeDataNode[] {
  const map = new Map<number, TreeDataNode & { children?: TreeDataNode[] }>();
  const root: TreeDataNode = {
    key: 'all',
    title: 'Все',
    children: [],
  };

  for (const item of data) {
    map.set(item.id, {
      title: item.name,
      key: String(item.id),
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
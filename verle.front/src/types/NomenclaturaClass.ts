import type { DataNode } from 'antd/es/tree';

export interface NomenclaturaClass {
  id: number;
  parentId?: number;
  name: string;
}

export interface NomenclaturaNode extends DataNode, NomenclaturaClass {
  children?: NomenclaturaNode[];
};

export function buildNomenclaturaClassesTree(data: NomenclaturaClass[]): NomenclaturaNode[] {
  const map = new Map<number, NomenclaturaNode & { children?: NomenclaturaNode[] }>();
  const root: NomenclaturaNode = {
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
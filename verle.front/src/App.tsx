import React from 'react'
import { useState, type ReactNode } from "react";
import { ConfigProvider, Menu, theme, type MenuProps } from 'antd';
import { store } from './store/store'
import { Provider } from 'react-redux'
import Nomenclatura from './features/nomenclatura/Nomenclatura';
import Brands from './features/nomenclatura/brands/Brands';
import NomenclaturaClassesTree from './features/nomenclatura/NomenclaturaClassesTree';
import SalesChannelsTree from './features/sales/SalesChannelsTree';
import Legals from './features/counterparts/Legals';
import Clients from './features/counterparts/Clients';

type MenuItem = Required<MenuProps>['items'][number] & {
  component?: ReactNode,
  children?: MenuItem[]
}

const items: MenuItem[] = [
  {
    label: 'Номенклатура',
    key: 'nc',
    children: [
      {
        label: 'Классы номенклатуры',
        key: 'nomenclatura_classes',
        component: <NomenclaturaClassesTree />,
      },
      {
        label: 'Бренды',
        key: 'brands',
        component: <Brands />,
      },
      {
        label: 'Номенклатура',
        key: 'nomenclatura',
        component: <Nomenclatura />,
      },
    ]
  },
  {
    label: 'Продажи',
    key: 'сс',
    children: [
      {
        label: 'Каналы продаж',
        key: 'sales_channels',
        component: <SalesChannelsTree />,
      },
    ]
  },
  {
    label: 'Контрагенты',
    key: 'counterparts',
    children: [
      {
        label: 'Юр.лица',
        key: 'legals',
        component: <Legals />,
      },
      {
        label: 'Клиенты',
        key: 'clients',
        component: <Clients />,
      },
    ]
  },
];

const App: React.FC = () => {
  const [current, setCurrent] = useState('brands');
  const isDark = window.matchMedia('(prefers-color-scheme: dark)').matches;

  function findComponent(items: MenuItem[], key: string): ReactNode {
    for (const item of items) {
      if (item.key === key) return item.component;
      if (item.children) {
        const found = findComponent(item.children, key);
        if (found) return found;
      }
    }
    return null;
  }

  return (
    <React.StrictMode>
      <ConfigProvider
        theme={{
          algorithm: isDark ? theme.darkAlgorithm : theme.defaultAlgorithm,
        }}
      >
        <Provider store={store}>
          <Menu
            style={{ paddingBottom: 10 }}
            onClick={({ key }) => setCurrent(key)}
            selectedKeys={[current]} mode="horizontal" items={items}
          />
          {findComponent(items, current)}
        </Provider>
      </ConfigProvider>
    </React.StrictMode>
  );
};

export default App;
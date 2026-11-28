import { Button, Flex, Space, Spin, Table } from "antd";
import { useState } from "react";
import { DeleteOutlined, EditOutlined, PlusOutlined, } from '@ant-design/icons';
import NomenclaturaEdit from "./NomenclaturaEdit";
import modal from "antd/es/modal";
import { useDeleteNomenclaturaMutation, useGetBrandsQuery, useGetNomenclaturaClassesQuery, useGetNomenclaturasQuery } from "../../store/api";

function Nomenclatura() {
  const { data, isLoading, refetch } = useGetNomenclaturasQuery();
  const { data: nomenclaturaClasses, isLoading: nomenclaturaClassesIsLoading } = useGetNomenclaturaClassesQuery();
  const { data: brands, isLoading: brandsIsLoading } = useGetBrandsQuery();

  const [deleteNomenclatura] = useDeleteNomenclaturaMutation();
  const showDeleteNomenclaturaConfirm = (id: number) => {
    modal.confirm({
      title: 'Подтвердите удаление',
      content: <>Номенклатура <b>{data?.find(x => x.id === id)?.name}</b> будет удалена, продолжить?</>,
      onOk: () => { deleteNomenclatura(id), refetch() }
    });
  };

  const [editingNomenclaturaId, setEditingNomenclaturaId] = useState(0);

  return (isLoading || nomenclaturaClassesIsLoading || brandsIsLoading) ? <Spin /> : !data ? 'Ошибка получения номенклатуры' : (
    <Flex style={{ flexDirection: 'column' }}>
      {editingNomenclaturaId != 0 && (
        <NomenclaturaEdit
          id={editingNomenclaturaId}
          onCancel={() => setEditingNomenclaturaId(0)}
          onOk={() => { setEditingNomenclaturaId(0); refetch(); } }
        />
      )}
      фыва
      <Space style={{ padding: 5 }}>
        <Button onClick={() => setEditingNomenclaturaId(-1)} icon={<PlusOutlined />} />
      </Space>
      <Table
        rowKey='id'
        dataSource={data.map(x => ({
          ...x,
          groupName: nomenclaturaClasses?.find(y => y.id === x.classId)?.name,
          brandName: brands?.find(y => y.id === x.brandId)?.name, // TODO получать с бека
        }))}
        pagination={false}
        columns={[
          { title: 'Id', dataIndex: 'id', },
          { title: 'Id1C', dataIndex: 'id1C', },
          { title: 'Name', dataIndex: 'name', },
          { title: 'Group', dataIndex: 'groupName', },
          { title: 'Brand', dataIndex: 'brandName', },
          { width: 20, render: record => <Button type='link' onClick={() => setEditingNomenclaturaId(record.id)}><EditOutlined /></Button> },
          { width: 20, render: record => <Button type='link'><DeleteOutlined onClick={() => showDeleteNomenclaturaConfirm(record.id)} /></Button> },
        ]}
      />
    </Flex>
  );
}

export default Nomenclatura;
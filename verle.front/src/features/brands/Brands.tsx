import { Button, Flex, Modal, Space, Spin, Table } from "antd";
import { useDeleteBrandMutation, useGetBrandGroupsQuery, useGetBrandsQuery } from "../../store/api";
import { useState } from "react";
import { DeleteOutlined, EditOutlined, PlusOutlined,  } from '@ant-design/icons';
import BrandEdit from "./BrandEdit";
import modal from "antd/es/modal";

function Brands() {
  const { data, isLoading } = useGetBrandsQuery();
  const { data: brandGroups, isLoading: brandGroupsIsLoading } = useGetBrandGroupsQuery();

  const [showConfirmDeleteId, setShowConfirmDeleteId] = useState(0);
  const [deleteBrand] = useDeleteBrandMutation();
  const showDeleteBrandConfirm = (id: number) => {
    modal.confirm({
      title: 'Подтвердите удаление',
      content: 'Бренд будет удален, продолжить?',
      onOk: () => deleteBrand(id),
    });
  };

  const [editingBrandId, setEditingBrandId] = useState(0);

  return (isLoading || brandGroupsIsLoading) ? <Spin /> : !data ? 'Ошибка получения брендов' : (
    <Flex style={{ flexDirection: 'column' }}>
      {editingBrandId != 0 && (
        <BrandEdit
          id={editingBrandId}
          onCancel={() => setEditingBrandId(0)}
          onOk={() => setEditingBrandId(0)}
        />
      )}
      <Space style={{ padding: 5 }}>
        <Button onClick={() => setEditingBrandId(-1)} icon={<PlusOutlined />} />
      </Space>
      <Table
        rowKey='Id'
        dataSource={data.map(x => ({ ...x, groupName: brandGroups?.find(y => y.id === x.groupId)?.name }))}
        pagination={false}
        columns={[
          { title: 'Id', dataIndex: 'id', },
          { title: 'Name', dataIndex: 'name', },
          { title: 'Group', dataIndex: 'groupName', },
          { width: 20, render: record => <Button type='link' onClick={() => setEditingBrandId(record.id)}><EditOutlined /></Button> },
          { width: 20, render: record => <Button type='link'><DeleteOutlined onClick={() => showDeleteBrandConfirm(record.id) } /></Button> },
        ]}
      />
    </Flex>
  );
}

export default Brands;
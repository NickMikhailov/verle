import { Flex, Spin, Table } from "antd";
import { useDeleteClientMutation, useGetClientsQuery } from "../../store/api";
import ClientEdit from "./ClientEdit";
import { useState } from "react";
import { DeleteOutlined, EditOutlined } from "@ant-design/icons";
import type { Client } from "../../types/Counterparts";
import modal from "antd/es/modal";

function Clients() {

  const { data, isLoading, error } = useGetClientsQuery();
  const [editId, setEditId] = useState<number | undefined>(undefined);

  const [deleteClient] = useDeleteClientMutation();
  const showDeleteClientConfirm = (id: number) => {
    modal.confirm({
      title: 'Подтвердите удаление',
      content: 'Клиент будет удален, продолжить?',
      onOk: () => deleteClient(id),
    });
  };

  return isLoading ? <Spin /> : (error || !data) ? 'ошибка' : (
    <>
      {editId && (
        <ClientEdit
          id={editId}
          onOk={() => setEditId(undefined)}
          onCancel={() => setEditId(undefined)}
        />
      )}
      <Table<Client>
        dataSource={data}
        columns={[
          { key: 'id', dataIndex: 'id', title: 'ID' },
          { key: 'name', dataIndex: 'name', title: 'Наименование' },
          { key: 'salesChannelName', dataIndex: 'salesChannelName', title: 'Канал продаж' },
          {
            key: 'actions',
            render: (_, r) => (
              <Flex>
                <EditOutlined onClick={() => setEditId(r.id)} />
                <DeleteOutlined onClick={() => showDeleteClientConfirm(r.id)} />
              </Flex>
            )},
        ]}
      />
    </>
  );
}

export default Clients;
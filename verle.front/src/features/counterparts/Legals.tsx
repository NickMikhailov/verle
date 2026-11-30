import { Flex, Spin, Table } from "antd";
import { useDeleteLegalMutation, useGetLegalsQuery } from "../../store/api";
import LegalEdit from "./LegalEdit";
import { useState } from "react";
import { DeleteOutlined, EditOutlined } from "@ant-design/icons";
import type { Legal } from "../../types/Counterparts";
import modal from "antd/es/modal";

function Legals() {

  const { data, isLoading, error } = useGetLegalsQuery();
  const [editId, setEditId] = useState<number | undefined>(undefined);

  const [deleteLegal] = useDeleteLegalMutation();
  const showDeleteLegalConfirm = (id: number) => {
    modal.confirm({
      title: 'Подтвердите удаление',
      content: 'Юр.лицо будет удалено, продолжить?',
      onOk: () => deleteLegal(id),
    });
  };

  return isLoading ? <Spin /> : (error || !data) ? 'ошибка' : (
    <>
      {editId && (
        <LegalEdit
          id={editId}
          onOk={() => setEditId(undefined)}
          onCancel={() => setEditId(undefined)}
        />
      )}
      <Table<Legal>
        dataSource={data}
        columns={[
          { key: 'id', dataIndex: 'id', title: 'ID' },
          { key: 'fullName', dataIndex: 'fullName', title: 'Полное наименование' },
          { key: 'shortName', dataIndex: 'shortName', title: 'Краткое наименование' },
          { key: 'inn', dataIndex: 'inn', title: 'ИНН' },
          { key: 'id1C', dataIndex: 'id1C', title: 'Id в 1C' },
          {
            key: 'actions',
            render: (_, r) => (
              <Flex>
                <EditOutlined onClick={() => setEditId(r.id)} />
                <DeleteOutlined onClick={() => showDeleteLegalConfirm(r.id)} />
              </Flex>
            )},
        ]}
      />
    </>
  );
}

export default Legals;
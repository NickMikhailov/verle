import { Form, Input, Modal, Select, Spin, } from "antd";
import { useForm, type FormProps } from "antd/es/form/Form";
import type { Client, Legal } from "../../types/Counterparts";
import { useGetClientQuery, useUpdateClientMutation, useCreateClientMutation, useGetLegalQuery, useUpdateLegalMutation, useCreateLegalMutation, useGetSalesChannelsQuery } from "../../store/api";
import SalesChannelsTree from "../sales/SalesChannelsTree";
import { useState } from "react";

function ClientEdit({ id, onOk, onCancel }: { id: number, onOk: () => void, onCancel: () => void }) {
  const { data: client, isLoading: clientIsLoading } = useGetClientQuery(id, { skip: id <= 0 });
  const [updateClient] = useUpdateClientMutation();
  const [createClient] = useCreateClientMutation();

  const { data: salesChannels, isLoading: salesChannelsIsLoading } = useGetSalesChannelsQuery();

  const { data: legal, isLoading: legalIsLoading } = useGetLegalQuery(client?.legalIds?.[0] ?? 0, { skip: !client?.legalIds?.[0] });
  const [updateLegal] = useUpdateLegalMutation();
  const [createLegal] = useCreateLegalMutation();

  const onFinish: FormProps<Client & Legal>['onFinish'] = async (values) => {
    if (id > 0) {
      await updateClient({ ...values, id: id });
      await updateLegal({ ...values, id: client?.legalIds?.[0] ?? 0 });
    } else {
      const l = await createLegal(values);
      if (l.data) {
        await createClient(values);
      }
    }

    onOk();
  };

  const [form] = useForm();
  const [open, setOpen] = useState(false);

  console.log(salesChannels);

  return (clientIsLoading || legalIsLoading) ? <Spin /> : ((!client || !legal) && id > 0) ? 'Ошибка получения данных клиента' : (
    <Modal
      title="Редактирование клиента"
      closable={{ 'aria-label': 'Custom Close Button' }}
      open={true}
      onOk={() => { form.submit(); onOk() }}
      onCancel={onCancel}
    >
      <Form
        form={form}
        initialValues={{ ...client, ...legal }}
        onFinish={onFinish}
        layout='vertical'
      >
        <Form.Item name="name" label="Наименование" rules={[{ required: true }]}>
          <Input />
        </Form.Item>
        <Form.Item name="salesChannelId" label="Канал продаж">
          <Select
            options={[]}
            open={open}
            loading={salesChannelsIsLoading}
            disabled={salesChannelsIsLoading}
            onOpenChange={setOpen}
            labelRender={e => salesChannels?.find(x => x.id === e.value)?.name ?? ''}
            popupRender={() => (
              <SalesChannelsTree
                defaultExpandedKeys={[0]}
                titleRender={x => x.name}
                onSelect={e => {
                  form.setFieldValue('salesChannelId', e[0]);
                  setOpen(false);
                }}
              />
            )}
          />
        </Form.Item>
        <Form.Item name="id1C" label="ID в 1C" rules={[{ required: true }]}>
          <Input />
        </Form.Item>
        <Form.Item name="fullName" label="Полное наименование" rules={[{ required: true }]}>
          <Input />
        </Form.Item>
        <Form.Item name="shortName" label="Краткое наименование">
          <Input />
        </Form.Item>
        <Form.Item name="inn" label="ИНН">
          <Input maxLength={12} />
        </Form.Item>
      </Form>
    </Modal>
  );
}

export default ClientEdit;
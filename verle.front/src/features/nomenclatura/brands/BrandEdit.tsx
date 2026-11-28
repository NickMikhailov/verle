import { Form, Input, Modal, Select, Spin, type FormProps, } from "antd";
import { useForm } from "antd/es/form/Form";
import { useGetBrandQuery, useGetBrandGroupsQuery, useUpdateBrandMutation, useCreateBrandMutation } from "../../../store/api";
import type { Brand } from "../../../types/Brand";

function BrandEdit({ id, onOk, onCancel }: { id: number, onOk: () => void, onCancel: () => void }) {
  const { data, isLoading } = useGetBrandQuery(id, {skip: id <= 0});
  const { data: brandGroups, isLoading: brandGroupsIsLoading } = useGetBrandGroupsQuery();
  const [updateBrand] = useUpdateBrandMutation();
  const [createBrand] = useCreateBrandMutation();

  const onFinish: FormProps<Brand>['onFinish'] = async (values) => {
    if (id > 0) {
      await updateBrand({
        ...data,
        id: id,
        groupId: values['groupId'],
        name: values['name']
      });
    } else {
      await createBrand({
        groupId: values['groupId'],
        name: values['name']
      });
    }

    onOk();
  };

  const [form] = useForm();

  return (isLoading || brandGroupsIsLoading) ? <Spin /> : (!data && id > 0) ? 'Ошибка получения бренда' : (
    <Modal
      title="Редактирование бренда"
      closable={{ 'aria-label': 'Custom Close Button' }}
      open={true}
      onOk={() => { form.submit(); onOk() }}
      onCancel={onCancel}
    >
      <Form
        form={form}
        initialValues={data}
        onFinish={onFinish}
      >
        <Form.Item name="name" label="Name" rules={[{ required: true }]}>
          <Input />
        </Form.Item>
        <Form.Item name="groupId" label="GroupId" rules={[{ required: true }]}>
          <Select options={brandGroups?.map(x => ({ value: x.id, label: x.name }))} />
        </Form.Item>
      </Form>
    </Modal>
  );
}

export default BrandEdit;
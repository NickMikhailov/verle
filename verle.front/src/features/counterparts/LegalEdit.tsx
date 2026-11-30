import { Form, Input, Modal, Select, Spin, type FormProps, } from "antd";
import { useForm } from "antd/es/form/Form";
import type { Legal } from "../../types/Counterparts";
import { useGetLegalQuery, useUpdateLegalMutation, useCreateLegalMutation } from "../../store/api";

function LegalEdit({ id, onOk, onCancel }: { id: number, onOk: () => void, onCancel: () => void }) {
  const { data, isLoading } = useGetLegalQuery(id, {skip: id <= 0});
  const [updateLegal] = useUpdateLegalMutation();
  const [createLegal] = useCreateLegalMutation();

  const onFinish: FormProps<Legal>['onFinish'] = async (values) => {
    if (id > 0) {
      await updateLegal({
        ...data,
        id: id,
        groupId: values['groupId'],
        name: values['name']
      });
    } else {
      await createLegal({
        groupId: values['groupId'],
        name: values['name']
      });
    }

    onOk();
  };

  const [form] = useForm();

  console.log(data);

  return isLoading ? <Spin /> : (!data && id > 0) ? 'Ошибка получения данных юр.лица' : (
    <Modal
      title="Редактирование юр.лица"
      closable={{ 'aria-label': 'Custom Close Button' }}
      open={true}
      onOk={() => { form.submit(); onOk() }}
      onCancel={onCancel}
    >
      <Form
        form={form}
        initialValues={data}
        onFinish={onFinish}
        layout='vertical'
      >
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

export default LegalEdit;
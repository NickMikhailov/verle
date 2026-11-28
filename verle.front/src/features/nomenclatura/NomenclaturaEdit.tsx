import { Form, Input, Modal, Select, Spin, Tree, type FormProps, } from "antd";
import { useCreateNomenclaturaMutation, useGetBrandsQuery, useGetNomenclaturaClassesQuery, useGetNomenclaturaQuery, useUpdateNomenclaturaMutation } from "../../store/api";
import type { Nomenclatura } from "../../types/Nomenclatura";
import { useForm } from "antd/es/form/Form";
import { useEffect, useState } from "react";
import { buildNomenclaturaClassesTree, type NomenclaturaNode } from "../../types/NomenclaturaClass";

function NomenclaturaEdit({ id, onOk, onCancel }: { id: number, onOk: () => void, onCancel: () => void }) {
  const { data, isLoading, refetch } = useGetNomenclaturaQuery(id, { skip: id <= 0 });
  const { data: brands, isLoading: brandsIsLoading } = useGetBrandsQuery();
  const { data: nomenclaturaClasses, isLoading: nomenclaturaClassesIsLoading } = useGetNomenclaturaClassesQuery();
  const [updateNomenclatura] = useUpdateNomenclaturaMutation();
  const [createNomenclatura] = useCreateNomenclaturaMutation();

  const onFinish: FormProps<Nomenclatura>['onFinish'] = async (values) => {
    try {
      if (id > 0) {
        await updateNomenclatura({
          ...data,
          ...values,
          brandId: values.brandId ?? 0,
        }).unwrap();
      } else {
        await createNomenclatura(values).unwrap();
      }
      onOk();
    } catch (e) {
      console.error('Ошибка сохранения:', e);
    }
  };

  const [form] = useForm();

  const [treeData, setTreeData] = useState<NomenclaturaNode[]>(nomenclaturaClasses ? buildNomenclaturaClassesTree(nomenclaturaClasses) : []);
  useEffect(() => {
    if (nomenclaturaClasses) {
      var t = buildNomenclaturaClassesTree(nomenclaturaClasses);
      setTreeData(t[0].children!);
    }
  }, [nomenclaturaClasses]);

  const [open, setOpen] = useState(false);

  return (isLoading) ? <Spin /> : (!data && id > 0) ? 'Ошибка получения номенклатуры' : (
    <Modal
      title="Редактирование номенклатуры"
      closable={{ 'aria-label': 'Custom Close Button' }}
      open={true}
      onOk={() => {
        form.validateFields();
        form.submit();
      }}
      onCancel={onCancel}
    >
      <Form
        form={form}
        initialValues={data}
        onFinish={onFinish}
      >
        <Form.Item required name="name" label="Name" rules={[{ required: true }]}>
          <Input />
        </Form.Item>
        <Form.Item required name="id1C" label="Id1C" rules={[{ required: true }]}>
          <Input />
        </Form.Item>
        <Form.Item name="classId" label="ClassId" rules={[{ required: true }]}>
          <Select
            options={[]}
            open={open}
            loading={nomenclaturaClassesIsLoading}
            disabled={nomenclaturaClassesIsLoading}
            onOpenChange={setOpen}
            labelRender={e => nomenclaturaClasses?.find(x => x.id === e.value)?.name ?? ''}
            popupRender={() => (
              <Tree
                defaultExpandedKeys={[0]}
                treeData={treeData}
                titleRender={x => x.name}
                onSelect={e => {
                  form.setFieldValue('classId', e[0]);
                  setOpen(false);
                }}
              />
            )}
          />
        </Form.Item>
        <Form.Item name="brandId" label="brandId">
          <Select
            allowClear={true}
            loading={brandsIsLoading}
            disabled={brandsIsLoading}
            options={(brands ?? []).map(b => ({ label: b.name, value: b.id }))}
          />
        </Form.Item>
      </Form>
    </Modal>
  );
}

export default NomenclaturaEdit;
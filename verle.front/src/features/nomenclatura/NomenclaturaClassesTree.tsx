import { useCreateNomenclaturaClassMutation, useDeleteNomenclaturaClassMutation, useGetNomenclaturaClassesQuery, useUpdateNomenclaturaClassMutation } from '../../store/api';
import type { HierarchyTreeProps } from '../../components/HierarchyTree';
import HierarchyTree from '../../components/HierarchyTree';

const NomenclaturaClassesTree = (props: Omit<HierarchyTreeProps, 'getData' | 'update' | 'create'>) => {
  const getData = useGetNomenclaturaClassesQuery();
  const createData = useCreateNomenclaturaClassMutation();
  const updateData = useUpdateNomenclaturaClassMutation();
  const deleteData = useDeleteNomenclaturaClassMutation();

  return (
    <HierarchyTree
      {...props}
      getData={getData}
      update={updateData}
      create={createData}
      delete={deleteData}
    />
  );
};

export default NomenclaturaClassesTree;
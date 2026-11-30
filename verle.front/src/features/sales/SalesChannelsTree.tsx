import { useCreateSalesChannelMutation, useDeleteSalesChannelMutation, useGetSalesChannelsQuery, useUpdateSalesChannelMutation } from '../../store/api';
import type { HierarchyTreeProps } from '../../components/HierarchyTree';
import HierarchyTree from '../../components/HierarchyTree';

const SalesChannelsTree = (props: Omit<HierarchyTreeProps, 'getData' | 'update' | 'create'>) => {
  const getData = useGetSalesChannelsQuery();
  const createData = useCreateSalesChannelMutation();
  const updateData = useUpdateSalesChannelMutation();
  const deleteData = useDeleteSalesChannelMutation();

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

export default SalesChannelsTree;
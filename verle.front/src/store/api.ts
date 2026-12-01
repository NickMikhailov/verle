import { createApi } from '@reduxjs/toolkit/query/react';
import { baseQuery } from './baseQuery';
import type { DictionaryRecord, Hierarchy } from '../types/shared.types';
import type { Brand } from '../types/brand';
import type { Nomenclatura } from '../types/nomenclatura';
import type { Client, Legal } from '../types/counterparts';

// eslint-disable-next-line @typescript-eslint/no-explicit-any
export function createVerleApi() {
  return createApi({
    reducerPath: 'api',
    baseQuery,
    tagTypes: [
      'Brands',
      'NomenclaturaClasses',
      'BrandGroups',
      'Nomenclatura',
      'SalesChannels',
      'Legals',
    ],
    endpoints: (builder) => ({
      getBrandGroups: builder.query<DictionaryRecord[], void>({
        query: () => `brandGroups`,
        providesTags: ['BrandGroups'],
      }),

      getBrands: builder.query<Brand[], void>({
        query: () => `brands`,
        providesTags: ['Brands'],
      }),

      getBrand: builder.query<Brand, number>({
        query: (id) => `brands/${id}`,
        providesTags: ['Brands'],
      }),

      updateBrand: builder.mutation<Brand, Brand>({
        query: ({ id, ...patch }) => ({
          url: `brands/${id}`,
          method: 'PATCH',
          body: patch,
        }),
        invalidatesTags: ['Brands']
      }),

      createBrand: builder.mutation<Brand, Omit<Brand, 'id'>>({
        query: (data) => ({
          url: 'brands',
          method: 'POST',
          body: data,
        }),
        invalidatesTags: ['Brands']
      }),

      deleteBrand: builder.mutation<void, number>({
        query: (id) => ({
          url: `brands/${id}`,
          method: 'DELETE',
        }),
        invalidatesTags: ['Brands']
      }),

      getNomenclaturaClasses: builder.query<Hierarchy[], void>({
        query: () => `NomenclaturaClass`,
        providesTags: ['NomenclaturaClasses'],
      }),

      getNomenclaturaClass: builder.query<Hierarchy, number>({
        query: (id) => `NomenclaturaClass/${id}`,
        providesTags: ['NomenclaturaClasses'],
      }),

      createNomenclaturaClass: builder.mutation<Hierarchy, Omit<Hierarchy, 'id'>>({
        query: ({ ...newGroup }) => ({
          url: 'NomenclaturaClass',
          method: 'POST',
          body: newGroup,
        }),
        invalidatesTags: ['NomenclaturaClasses']
      }),

      updateNomenclaturaClass: builder.mutation<Hierarchy, Hierarchy>({
        query: (data) => ({
          url: `NomenclaturaClass/${data.id}`,
          method: 'PATCH',
          body: data,
        }),
        //invalidatesTags: ['NomenclaturaClasses']
      }),

      deleteNomenclaturaClass: builder.mutation<void, number>({
        query: (id) => ({
          url: `NomenclaturaClass/${id}`,
          method: 'DELETE',
        }),
        //invalidatesTags: ['NomenclaturaClasses']
      }),


      getSalesChannels: builder.query<Hierarchy[], void>({
        query: () => `SalesChannel`,
        providesTags: ['SalesChannels'],
      }),

      getSalesChannel: builder.query<Hierarchy, number>({
        query: (id) => `SalesChannel/${id}`,
        providesTags: ['SalesChannels'],
      }),

      createSalesChannel: builder.mutation<Hierarchy, Omit<Hierarchy, 'id'>>({
        query: (data) => ({
          url: 'SalesChannel',
          method: 'POST',
          body: data
        }),
        invalidatesTags: ['SalesChannels']
      }),

      updateSalesChannel: builder.mutation<Hierarchy, Hierarchy>({
        query: (data) => ({
          url: `SalesChannel/${data.id}`,
          method: 'PATCH',
          body: data,
        }),
        //invalidatesTags: ['SalesChannels']
      }),

      deleteSalesChannel: builder.mutation<void, number>({
        query: (id) => ({
          url: `SalesChannel/${id}`,
          method: 'DELETE',
        }),
        //invalidatesTags: ['SalesChannels']
      }),

      getNomenclaturas: builder.query<Nomenclatura[], void>({
        query: () => `Nomenclatura`,
        providesTags: ['Nomenclatura'],
      }),

      getNomenclatura: builder.query<Nomenclatura, number>({
        query: (id) => `Nomenclatura/${id}`,
        providesTags: ['Nomenclatura'],
      }),

      createNomenclatura: builder.mutation<Nomenclatura, Omit<Nomenclatura, 'id'>>({
        query: (data) => ({
          url: 'Nomenclatura',
          method: 'POST',
          body: data,
        }),
        invalidatesTags: ['Nomenclatura']
      }),

      updateNomenclatura: builder.mutation<Nomenclatura, Omit<Partial<Nomenclatura>, 'id' > & { id: number }>({
        query: (data) => ({
          url: `Nomenclatura/${data.id}`,
          method: 'PATCH',
          body: data,
        }),
        invalidatesTags: ['Nomenclatura']
      }),

      deleteNomenclatura: builder.mutation<void, number>({
        query: (id) => ({
          url: `Nomenclatura/${id}`,
          method: 'DELETE',
        }),
        invalidatesTags: ['Nomenclatura']
      }),

      getLegals: builder.query<Legal[], void>({
        query: () => `Legals`,
        providesTags: ['Legals'],
      }),

      getLegal: builder.query<Legal, number>({
        query: (id) => `Legals/${id}`,
        providesTags: ['Legals'],
      }),

      createLegal: builder.mutation<Legal, Omit<Legal, 'id'>>({
        query: (data) => ({
          url: 'Legals',
          method: 'POST',
          body: data,
        }),
        invalidatesTags: ['Legals']
      }),

      updateLegal: builder.mutation<Legal, Omit<Partial<Legal>, 'id'> & {id: number}>({
        query: (data) => ({
          url: `Legals/${data.id}`,
          method: 'PATCH',
          body: data,
        }),
        invalidatesTags: ['Legals']
      }),

      deleteLegal: builder.mutation<void, number>({
        query: (id) => ({
          url: `Legals/${id}`,
          method: 'DELETE',
        }),
        invalidatesTags: ['Legals']
      }),



      getClients: builder.query<Client[], void>({
        query: () => `Clients`,
        providesTags: ['Legals'],
      }),

      getClient: builder.query<Client, number>({
        query: (id) => `Clients/${id}`,
        providesTags: ['Legals'],
      }),

      createClient: builder.mutation<Client, Omit<Client, 'id'>>({
        query: (data) => ({
          url: 'Clients',
          method: 'POST',
          body: data,
        }),
        invalidatesTags: ['Legals']
      }),

      updateClient: builder.mutation<Client, Omit<Partial<Client>, 'id'> & { id: number }>({
        query: (data) => ({
          url: `Clients/${data.id}`,
          method: 'PATCH',
          body: data,
        }),
        invalidatesTags: ['Legals']
      }),

      deleteClient: builder.mutation<void, number>({
        query: (id) => ({
          url: `Clients/${id}`,
          method: 'DELETE',
        }),
        invalidatesTags: ['Legals']
      }),

    }),
  });
}

export const api = createVerleApi();

export const {
  useGetBrandQuery,
  useGetBrandsQuery,
  useGetBrandGroupsQuery,
  useUpdateBrandMutation,
  useDeleteBrandMutation,
  useCreateBrandMutation,

  useGetSalesChannelsQuery,
  useGetSalesChannelQuery,
  useCreateSalesChannelMutation,
  useUpdateSalesChannelMutation,
  useDeleteSalesChannelMutation,

  useGetNomenclaturaClassQuery,
  useGetNomenclaturaClassesQuery,
  useCreateNomenclaturaClassMutation,
  useUpdateNomenclaturaClassMutation,
  useDeleteNomenclaturaClassMutation,

  useGetNomenclaturaQuery,
  useGetNomenclaturasQuery,
  useUpdateNomenclaturaMutation,
  useDeleteNomenclaturaMutation,
  useCreateNomenclaturaMutation,

  useGetLegalsQuery,
  useGetLegalQuery,
  useUpdateLegalMutation,
  useDeleteLegalMutation,
  useCreateLegalMutation,

  useGetClientsQuery,
  useGetClientQuery,
  useUpdateClientMutation,
  useDeleteClientMutation,
  useCreateClientMutation,
} = api;

export type TimelineApi = typeof api;
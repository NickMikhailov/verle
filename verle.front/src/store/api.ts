import { createApi } from '@reduxjs/toolkit/query/react';
import { baseQuery } from './baseQuery';
import type { Brand } from '../types/Brand';
import type { DictionaryRecord, Hierarchy } from '../types/shared.types';
import type { Nomenclatura } from '../types/Nomenclatura';

// eslint-disable-next-line @typescript-eslint/no-explicit-any
export function createVerleApi() {
  return createApi({
    reducerPath: 'api',
    baseQuery,
    tagTypes: ['Brands', 'NomenclaturaClasses', 'BrandGroups', 'Nomenclatura', 'SalesChannels'],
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
        query: ({ ...newBrand }) => ({
          url: 'brands',
          method: 'POST',
          body: newBrand,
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
        query: ({ ...data }) => ({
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
        query: ({ ...data }) => ({
          url: 'Nomenclatura',
          method: 'POST',
          body: data,
        }),
        invalidatesTags: ['Nomenclatura']
      }),

      updateNomenclatura: builder.mutation<Nomenclatura, Nomenclatura>({
        query: ({ ...data }) => ({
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
} = api;

export type TimelineApi = typeof api;
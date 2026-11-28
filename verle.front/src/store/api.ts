import { createApi } from '@reduxjs/toolkit/query/react';
import { baseQuery } from './baseQuery';
import type { Brand } from '../types/Brand';
import type { NomenclaturaClass } from '../types/NomenclaturaClass';
import type { DictionaryRecord } from '../types/shared.types';

// eslint-disable-next-line @typescript-eslint/no-explicit-any
export function createVerleApi() {
  return createApi({
    reducerPath: 'api',
    baseQuery,
    tagTypes: ['Brands', 'NomenclaturaClasses', 'BrandGroups'],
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

      getNomenclaturaClasses: builder.query<NomenclaturaClass[], void>({
        query: () => `NomenclaturaClass`,
        providesTags: ['NomenclaturaClasses'],
      }),

      getNomenclaturaClass: builder.query<NomenclaturaClass, number>({
        query: (id) => `NomenclaturaClass/${id}`,
        providesTags: ['NomenclaturaClasses'],
      }),

      createNomenclaturaClass: builder.mutation<NomenclaturaClass, Omit<NomenclaturaClass, 'id'>>({
        query: ({ ...newGroup }) => ({
          url: 'NomenclaturaClass',
          method: 'POST',
          body: newGroup,
        }),
        invalidatesTags: ['NomenclaturaClasses']
      }),

      updateNomenclaturaClass: builder.mutation <NomenclaturaClass, NomenclaturaClass>({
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
  useGetNomenclaturaClassQuery,
  useGetNomenclaturaClassesQuery,
  useCreateNomenclaturaClassMutation,
  useUpdateNomenclaturaClassMutation,
  useDeleteNomenclaturaClassMutation,
} = api;

export type TimelineApi = typeof api;
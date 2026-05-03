/* eslint-disable */
/* tslint:disable */
// @ts-nocheck

import { AxiosResponse } from 'axios'
import { ContentType, HttpClient, RequestParams } from './http-client'

export class DongleApi<SecurityDataType = unknown> extends HttpClient<SecurityDataType> {
  /**
   * @tags dongle
   * @name Get
   * @summary 查询加密狗
   * @request GET:/api/admin/dongle/get
   * @secure
   */
  get = (
    query?: { /** @format int64 */ id?: number },
    params: RequestParams = {}
  ) =>
    this.request<AxiosResponse, any>({
      path: `/api/admin/dongle/get`,
      method: 'GET',
      query: query,
      secure: true,
      format: 'json',
      ...params,
    })

  /**
   * @tags dongle
   * @name GetPage
   * @summary 查询分页
   * @request POST:/api/admin/dongle/get-page
   * @secure
   */
  getPage = (data: any, params: RequestParams = {}) =>
    this.request<AxiosResponse, any>({
      path: `/api/admin/dongle/get-page`,
      method: 'POST',
      body: data,
      secure: true,
      type: ContentType.Json,
      format: 'json',
      ...params,
    })

  /**
   * @tags dongle
   * @name Add
   * @summary 新增
   * @request POST:/api/admin/dongle/add
   * @secure
   */
  add = (data: any, params: RequestParams = {}) =>
    this.request<AxiosResponse, any>({
      path: `/api/admin/dongle/add`,
      method: 'POST',
      body: data,
      secure: true,
      type: ContentType.Json,
      format: 'json',
      ...params,
    })

  /**
   * @tags dongle
   * @name Update
   * @summary 修改
   * @request PUT:/api/admin/dongle/update
   * @secure
   */
  update = (data: any, params: RequestParams = {}) =>
    this.request<AxiosResponse, any>({
      path: `/api/admin/dongle/update`,
      method: 'PUT',
      body: data,
      secure: true,
      type: ContentType.Json,
      ...params,
    })

  /**
   * @tags dongle
   * @name Delete
   * @summary 彻底删除
   * @request DELETE:/api/admin/dongle/delete
   * @secure
   */
  delete = (
    query?: { /** @format int64 */ id?: number },
    params: RequestParams = {}
  ) =>
    this.request<AxiosResponse, any>({
      path: `/api/admin/dongle/delete`,
      method: 'DELETE',
      query: query,
      secure: true,
      ...params,
    })

  /**
   * @tags dongle
   * @name SoftDelete
   * @summary 软删除
   * @request DELETE:/api/admin/dongle/soft-delete
   * @secure
   */
  softDelete = (
    query?: { /** @format int64 */ id?: number },
    params: RequestParams = {}
  ) =>
    this.request<AxiosResponse, any>({
      path: `/api/admin/dongle/soft-delete`,
      method: 'DELETE',
      query: query,
      secure: true,
      ...params,
    })

  /**
   * @tags dongle
   * @name BatchSoftDelete
   * @summary 批量软删除
   * @request PUT:/api/admin/dongle/batch-soft-delete
   * @secure
   */
  batchSoftDelete = (data: number[], params: RequestParams = {}) =>
    this.request<AxiosResponse, any>({
      path: `/api/admin/dongle/batch-soft-delete`,
      method: 'PUT',
      body: data,
      secure: true,
      type: ContentType.Json,
      ...params,
    })

  /**
   * @tags dongle
   * @name SetEnable
   * @summary 设置启用
   * @request POST:/api/admin/dongle/set-enable
   * @secure
   */
  setEnable = (data: { dongleId: number; enabled: boolean }, params: RequestParams = {}) =>
    this.request<AxiosResponse, any>({
      path: `/api/admin/dongle/set-enable`,
      method: 'POST',
      body: data,
      secure: true,
      type: ContentType.Json,
      ...params,
    })

  /**
   * @tags dongle
   * @name GetUserDonglePage
   * @summary 用户授权分页
   * @request POST:/api/admin/dongle/get-user-dongle-page
   * @secure
   */
  getUserDonglePage = (data: any, params: RequestParams = {}) =>
    this.request<AxiosResponse, any>({
      path: `/api/admin/dongle/get-user-dongle-page`,
      method: 'POST',
      body: data,
      secure: true,
      type: ContentType.Json,
      format: 'json',
      ...params,
    })

  /**
   * @tags dongle
   * @name AddUserDongle
   * @summary 添加用户授权
   * @request POST:/api/admin/dongle/add-user-dongle
   * @secure
   */
  addUserDongle = (data: { dongleId: number; userId: number; enabled: boolean; description?: string }, params: RequestParams = {}) =>
    this.request<AxiosResponse, any>({
      path: `/api/admin/dongle/add-user-dongle`,
      method: 'POST',
      body: data,
      secure: true,
      type: ContentType.Json,
      format: 'json',
      ...params,
    })

  /**
   * @tags dongle
   * @name DeleteUserDongle
   * @summary 删除用户授权
   * @request DELETE:/api/admin/dongle/delete-user-dongle
   * @secure
   */
  deleteUserDongle = (
    query?: { /** @format int64 */ id?: number },
    params: RequestParams = {}
  ) =>
    this.request<AxiosResponse, any>({
      path: `/api/admin/dongle/delete-user-dongle`,
      method: 'DELETE',
      query: query,
      secure: true,
      ...params,
    })

  /**
   * @tags dongle
   * @name VerifyDongle
   * @summary 验证加密狗
   * @request GET:/api/admin/dongle/verify-dongle
   * @secure
   */
  verifyDongle = (
    query?: { dongleId?: string; signature?: string },
    params: RequestParams = {}
  ) =>
    this.request<AxiosResponse, any>({
      path: `/api/admin/dongle/verify-dongle`,
      method: 'GET',
      query: query,
      secure: true,
      format: 'json',
      ...params,
    })
}

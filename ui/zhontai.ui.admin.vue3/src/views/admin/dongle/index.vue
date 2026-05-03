<template>
  <my-layout>
    <el-card class="my-query-box mt8" shadow="never" :body-style="{ paddingBottom: '0' }">
      <el-form :inline="true" @submit.stop.prevent>
        <el-form-item :label="t('硬件ID')">
          <el-input v-model="state.filter.dongleId" :placeholder="t('硬件ID')" @keyup.enter="onQuery" />
        </el-form-item>
        <el-form-item :label="t('名称')">
          <el-input v-model="state.filter.name" :placeholder="t('名称')" @keyup.enter="onQuery" />
        </el-form-item>
        <el-form-item>
          <el-button auto-insert-space type="primary" icon="ele-Search" @click="onQuery">{{ t('查询') }}</el-button>
          <el-button auto-insert-space v-auth="'api:admin:dongle:add'" type="primary" icon="ele-Plus" @click="onAdd">{{ t('新增') }}</el-button>
        </el-form-item>
      </el-form>
    </el-card>

    <el-card class="my-fill mt8" shadow="never">
      <el-table v-loading="state.loading" :data="state.dongleListData" row-key="id" height="'100%'" style="width: 100%; height: 100%" border>
        <el-table-column prop="dongleId" :label="t('硬件ID')" min-width="180" show-overflow-tooltip />
        <el-table-column prop="model" :label="t('型号')" width="120" show-overflow-tooltip />
        <el-table-column prop="name" :label="t('名称')" min-width="140" show-overflow-tooltip />
        <el-table-column :label="t('状态')" width="88" align="center" fixed="right">
          <template #default="{ row }">
            <el-switch
              v-if="auth('api:admin:dongle:set-enable')"
              v-model="row.enabled"
              :loading="row.loading"
              :active-value="true"
              :inactive-value="false"
              inline-prompt
              :active-text="t('启用')"
              :inactive-text="t('禁用')"
              :before-change="() => onSetEnable(row)"
            />
            <template v-else>
              <el-tag type="success" v-if="row.enabled">{{ t('启用') }}</el-tag>
              <el-tag type="danger" v-else>{{ t('禁用') }}</el-tag>
            </template>
          </template>
        </el-table-column>
        <el-table-column :label="t('过期时间')" width="120" align="center">
          <template #default="{ row }">
            {{ row.expireTime || t('永不过期') }}
          </template>
        </el-table-column>
        <el-table-column :label="t('操作')" width="160" header-align="center" align="center" fixed="right">
          <template #default="{ row }">
            <el-button auto-insert-space v-auth="'api:admin:dongle:update'" icon="ele-EditPen" text type="primary" @click="onEdit(row)">
              {{ t('编辑') }}
            </el-button>
            <my-dropdown-more v-auths="['api:admin:dongle:soft-delete', 'api:admin:dongle:user-dongle-page']">
              <template #dropdown>
                <el-dropdown-menu>
                  <el-dropdown-item v-if="auth('api:admin:dongle:user-dongle-page')" @click="onUserAuth(row)">
                    {{ t('用户授权') }}
                  </el-dropdown-item>
                  <el-dropdown-item v-if="auth('api:admin:dongle:soft-delete')" @click="onDelete(row)">
                    {{ t('删除') }}
                  </el-dropdown-item>
                </el-dropdown-menu>
              </template>
            </my-dropdown-more>
          </template>
        </el-table-column>
      </el-table>

      <div class="my-flex my-flex-end" style="margin-top: 10px">
        <el-pagination
          v-model:currentPage="state.pageInput.currentPage"
          v-model:page-size="state.pageInput.pageSize"
          :total="state.total"
          :page-sizes="[10, 20, 50, 100]"
          background
          @size-change="onSizeChange"
          @current-change="onCurrentChange"
          layout="total, sizes, prev, pager, next, jumper"
        />
      </div>
    </el-card>

    <dongle-form ref="dongleFormRef" :title="state.dongleFormTitle"></dongle-form>
    <user-dongle-dialog ref="userDongleDialogRef" />
  </my-layout>
</template>

<script lang="ts" setup name="admin/dongle">
import { DongleApi } from '/@/api/admin/Dongle'
import eventBus from '/@/utils/mitt'
import { auth } from '/@/utils/authFunction'
import { t } from '/@/i18n'

const dongleFormRef = useTemplateRef('dongleFormRef')
const userDongleDialogRef = useTemplateRef('userDongleDialogRef')

const DongleForm = defineAsyncComponent(() => import('./components/dongle-form.vue'))
const UserDongleDialog = defineAsyncComponent(() => import('./components/user-dongle-dialog.vue'))
const MyDropdownMore = defineAsyncComponent(() => import('/@/components/my-dropdown-more/index.vue'))

const { proxy } = getCurrentInstance() as any

const state = reactive({
  loading: false,
  dongleFormTitle: '',
  total: 0,
  filter: {
    dongleId: '',
    name: '',
  },
  pageInput: {
    currentPage: 1,
    pageSize: 20,
  } as any,
  dongleListData: [] as any[],
})

onMounted(() => {
  onQuery()
  eventBus.off('refreshDongle')
  eventBus.on('refreshDongle', async () => {
    onQuery()
  })
})

onBeforeMount(() => {
  eventBus.off('refreshDongle')
})

const onQuery = async () => {
  state.loading = true
  state.pageInput.filter = state.filter
  const res = await new DongleApi().getPage(state.pageInput).catch(() => {
    state.loading = false
  })

  state.dongleListData = res?.data?.list ?? []
  state.total = res?.data?.total ?? 0
  state.loading = false
}

const onAdd = () => {
  state.dongleFormTitle = t('新增加密狗')
  dongleFormRef.value?.open()
}

const onEdit = (row: any) => {
  state.dongleFormTitle = t('编辑加密狗')
  dongleFormRef.value?.open(row)
}

const onDelete = (row: any) => {
  proxy.$modal
    .confirmDelete(t('确定要删除【{name}】?', { name: row.name || row.dongleId }))
    .then(async () => {
      await new DongleApi().softDelete({ id: row.id }, { loading: true, showSuccessMessage: true })
      onQuery()
    })
    .catch(() => {})
}

const onSetEnable = (row: any & { loading: boolean }) => {
  return new Promise((resolve, reject) => {
    proxy.$modal
      .confirm(t('确定要{action}【{name}】?', { action: row.enabled ? t('禁用') : t('启用'), name: row.name || row.dongleId }))
      .then(async () => {
        row.loading = true
        const res = await new DongleApi()
          .setEnable({ dongleId: row.id, enabled: !row.enabled }, { showSuccessMessage: true })
          .catch(() => {
            reject(new Error('Error'))
          })
          .finally(() => {
            row.loading = false
          })
        if (res && res.success) {
          resolve(true)
        } else {
          reject(new Error('Cancel'))
        }
      })
      .catch(() => {
        reject(new Error('Cancel'))
      })
  })
}

const onUserAuth = (row: any) => {
  userDongleDialogRef.value?.open(row)
}

const onSizeChange = (val: number) => {
  state.pageInput.currentPage = 1
  state.pageInput.pageSize = val
  onQuery()
}

const onCurrentChange = (val: number) => {
  state.pageInput.currentPage = val
  onQuery()
}
</script>

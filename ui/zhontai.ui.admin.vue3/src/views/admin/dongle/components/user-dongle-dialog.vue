<template>
  <div>
    <el-dialog
      v-model="state.showDialog"
      destroy-on-close
      :title="t('用户授权 - ') + state.dongleName"
      draggable
      :close-on-click-modal="false"
      :close-on-press-escape="false"
      width="800px"
    >
      <div class="mb10">
        <el-button auto-insert-space v-auth="'api:admin:dongle:add-user-dongle'" type="primary" icon="ele-Plus" @click="onAddUser">
          {{ t('添加授权用户') }}
        </el-button>
      </div>

      <el-table v-loading="state.loading" :data="state.userDongleList" row-key="id" border>
        <el-table-column prop="userName" :label="t('用户名')" width="140" />
        <el-table-column prop="userRealName" :label="t('姓名')" width="120" />
        <el-table-column :label="t('状态')" width="88" align="center">
          <template #default="{ row }">
            <el-tag type="success" v-if="row.enabled">{{ t('启用') }}</el-tag>
            <el-tag type="danger" v-else>{{ t('禁用') }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="description" :label="t('备注')" min-width="160" show-overflow-tooltip />
        <el-table-column prop="createdTime" :label="t('创建时间')" width="170" />
        <el-table-column :label="t('操作')" width="80" header-align="center" align="center">
          <template #default="{ row }">
            <el-button
              auto-insert-space
              v-auth="'api:admin:dongle:delete-user-dongle'"
              icon="ele-Delete"
              text
              type="danger"
              @click="onDeleteUser(row)"
            >
              {{ t('删除') }}
            </el-button>
          </template>
        </el-table-column>
      </el-table>

      <div class="my-flex my-flex-end" style="margin-top: 10px">
        <el-pagination
          v-model:currentPage="state.pageInput.currentPage"
          v-model:page-size="state.pageInput.pageSize"
          :total="state.total"
          :page-sizes="[10, 20, 50]"
          background
          @size-change="onSizeChange"
          @current-change="onCurrentChange"
          layout="total, sizes, prev, pager, next, jumper"
        />
      </div>
    </el-dialog>

    <!-- 添加用户弹窗 -->
    <el-dialog v-model="state.showAddDialog" :title="t('添加授权用户')" destroy-on-close width="500px">
      <el-form ref="addFormRef" :model="state.addForm" label-width="80px">
        <el-form-item :label="t('选择用户')" prop="userId" :rules="[{ required: true, message: t('请选择用户'), trigger: 'change' }]">
          <my-select-user v-model="state.addForm.userId" />
        </el-form-item>
        <el-form-item :label="t('启用')" prop="enabled">
          <el-switch v-model="state.addForm.enabled" />
        </el-form-item>
        <el-form-item :label="t('备注')">
          <el-input v-model="state.addForm.description" type="textarea" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button auto-insert-space @click="state.showAddDialog = false">{{ t('取消') }}</el-button>
        <el-button auto-insert-space type="primary" @click="onSureAdd" :loading="state.addLoading">{{ t('确定') }}</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script lang="ts" setup name="admin/dongle/userDongleDialog">
import { DongleApi } from '/@/api/admin/Dongle'
import { auth } from '/@/utils/authFunction'
import { t } from '/@/i18n'

const MySelectUser = defineAsyncComponent(() => import('/@/views/admin/user/components/my-select-user.vue'))

const { proxy } = getCurrentInstance() as any

const state = reactive({
  showDialog: false,
  showAddDialog: false,
  addLoading: false,
  loading: false,
  dongleId: 0,
  dongleName: '',
  total: 0,
  pageInput: {
    currentPage: 1,
    pageSize: 20,
  } as any,
  userDongleList: [] as any[],
  addForm: {
    userId: null as number | null,
    enabled: true,
    description: '',
  },
})

const onQuery = async () => {
  state.loading = true
  state.pageInput.filter = { dongleId: state.dongleId }
  const res = await new DongleApi().getUserDonglePage(state.pageInput).catch(() => {
    state.loading = false
  })
  state.userDongleList = res?.data?.list ?? []
  state.total = res?.data?.total ?? 0
  state.loading = false
}

const open = (row: any) => {
  state.dongleId = row.id
  state.dongleName = row.name || row.dongleId
  state.pageInput.currentPage = 1
  state.showDialog = true
  onQuery()
}

const onAddUser = () => {
  state.addForm = { userId: null, enabled: true, description: '' }
  state.showAddDialog = true
}

const onSureAdd = async () => {
  if (!state.addForm.userId) {
    proxy.$modal.msgWarning(t('请选择用户'))
    return
  }

  state.addLoading = true
  const res = await new DongleApi()
    .addUserDongle({
      dongleId: state.dongleId,
      userId: state.addForm.userId,
      enabled: state.addForm.enabled,
      description: state.addForm.description,
    }, { showSuccessMessage: true })
    .catch(() => {
      state.addLoading = false
    })
  state.addLoading = false

  if (res?.success) {
    state.showAddDialog = false
    onQuery()
  }
}

const onDeleteUser = (row: any) => {
  proxy.$modal
    .confirmDelete(t('确定要取消【{name}】的授权?', { name: row.userName }))
    .then(async () => {
      await new DongleApi().deleteUserDongle({ id: row.id }, { loading: true, showSuccessMessage: true })
      onQuery()
    })
    .catch(() => {})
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

defineExpose({
  open,
})
</script>

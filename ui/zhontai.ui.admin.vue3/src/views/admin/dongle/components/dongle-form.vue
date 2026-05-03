<template>
  <div>
    <el-dialog
      v-model="state.showDialog"
      destroy-on-close
      :title="title"
      draggable
      :close-on-click-modal="false"
      :close-on-press-escape="false"
      width="700px"
    >
      <el-form ref="formRef" :model="form" label-width="100px">
        <el-row :gutter="35">
          <el-col :xs="24" :sm="24" :md="24" :lg="24" :xl="24">
            <el-form-item :label="t('硬件ID')" prop="dongleId" :rules="[{ required: true, message: t('请输入硬件ID'), trigger: ['blur', 'change'] }]">
              <el-input v-model="form.dongleId" autocomplete="off" :disabled="isUpdate" />
            </el-form-item>
          </el-col>
          <el-col :xs="24" :sm="12" :md="12" :lg="12" :xl="12">
            <el-form-item :label="t('型号')" prop="model">
              <el-input v-model="form.model" autocomplete="off" />
            </el-form-item>
          </el-col>
          <el-col :xs="24" :sm="12" :md="12" :lg="12" :xl="12">
            <el-form-item :label="t('名称')" prop="name">
              <el-input v-model="form.name" autocomplete="off" />
            </el-form-item>
          </el-col>
          <el-col :xs="24" :sm="12" :md="12" :lg="12" :xl="12">
            <el-form-item :label="t('过期时间')" prop="expireTime">
              <el-date-picker v-model="form.expireTime" type="datetime" :placeholder="t('选择过期时间')" class="w100" value-format="YYYY-MM-DD HH:mm:ss" />
            </el-form-item>
          </el-col>
          <el-col :xs="24" :sm="12" :md="12" :lg="12" :xl="12">
            <el-form-item :label="t('启用')" prop="enabled">
              <el-switch v-model="form.enabled" :active-text="t('启用')" :inactive-text="t('禁用')" />
            </el-form-item>
          </el-col>
          <el-col v-if="!isUpdate" :xs="24" :sm="24" :md="24" :lg="24" :xl="24">
            <el-form-item :label="t('加密密钥')" prop="secretKey">
              <template #label>
                <div class="my-flex-y-center">
                  {{ t('加密密钥') }}
                  <el-tooltip effect="dark" placement="top">
                    <template #content>{{ t('选填，不填则自动生成') }}</template>
                    <SvgIcon name="ele-InfoFilled" class="ml5" />
                  </el-tooltip>
                </div>
              </template>
              <el-input v-model="form.secretKey" autocomplete="off" show-password />
            </el-form-item>
          </el-col>
          <el-col :xs="24" :sm="24" :md="24" :lg="24" :xl="24">
            <el-form-item :label="t('备注')">
              <el-input v-model="form.description" clearable type="textarea" />
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button auto-insert-space @click="onCancel">{{ t('取消') }}</el-button>
          <el-button auto-insert-space type="primary" @click="onSure" :loading="state.sureLoading">{{ t('确定') }}</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script lang="ts" setup name="admin/dongle/form">
import { DongleApi } from '/@/api/admin/Dongle'
import eventBus from '/@/utils/mitt'
import { t } from '/@/i18n'

defineProps({
  title: {
    type: String,
    default: '',
  },
})

const { proxy } = getCurrentInstance() as any

const formRef = useTemplateRef('formRef')

const state = reactive({
  showDialog: false,
  sureLoading: false,
  form: {} as any,
})
const { form } = toRefs(state)

const isUpdate = computed(() => {
  return state.form.id > 0
})

// 打开对话框
const open = async (row: any = {}) => {
  if (row.id > 0) {
    const res = await new DongleApi().get({ id: row.id }, { loading: true }).catch(() => {
      proxy.$modal.closeLoading()
    })

    if (res?.success) {
      state.form = res.data
    }
  } else {
    state.form = { enabled: true } as any
  }
  state.showDialog = true
}

// 取消
const onCancel = () => {
  state.showDialog = false
}

// 确定
const onSure = () => {
  formRef.value.validate(async (valid: boolean) => {
    if (!valid) return

    state.sureLoading = true
    let res = {} as any
    if (state.form.id != undefined && state.form.id > 0) {
      res = await new DongleApi().update(state.form, { showSuccessMessage: true }).catch(() => {
        state.sureLoading = false
      })
    } else {
      res = await new DongleApi().add(state.form, { showSuccessMessage: true }).catch(() => {
        state.sureLoading = false
      })
    }
    state.sureLoading = false

    if (res?.success) {
      eventBus.emit('refreshDongle')
      state.showDialog = false
    }
  })
}

defineExpose({
  open,
})
</script>

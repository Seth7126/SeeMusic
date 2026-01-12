using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace CodeStage.AntiCheat.Genuine.CodeHash
{
	// Token: 0x02000034 RID: 52
	public class BaseWorker : Object
	{
		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000472 RID: 1138 RVA: 0x0001B890 File Offset: 0x00019A90
		// (set) Token: 0x06000473 RID: 1139 RVA: 0x0001B8E8 File Offset: 0x00019AE8
		public unsafe HashGeneratorResult Result
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseWorker.NativeMethodInfoPtr_get_Result_Public_get_HashGeneratorResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<HashGeneratorResult>(intPtr3) : null;
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseWorker.NativeMethodInfoPtr_set_Result_Private_set_Void_HashGeneratorResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000474 RID: 1140 RVA: 0x0001B944 File Offset: 0x00019B44
		// (set) Token: 0x06000475 RID: 1141 RVA: 0x0001B994 File Offset: 0x00019B94
		public unsafe bool IsBusy
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 517541, RefRangeEnd = 517542, XrefRangeStart = 517541, XrefRangeEnd = 517542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseWorker.NativeMethodInfoPtr_get_IsBusy_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseWorker.NativeMethodInfoPtr_set_IsBusy_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x0001B9E8 File Offset: 0x00019BE8
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 736008, RefRangeEnd = 736022, XrefRangeStart = 736008, XrefRangeEnd = 736022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Execute()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseWorker.NativeMethodInfoPtr_Execute_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x0001BA38 File Offset: 0x00019C38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098399, XrefRangeEnd = 1098400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Complete(HashGeneratorResult result)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseWorker.NativeMethodInfoPtr_Complete_Protected_Virtual_New_Void_HashGeneratorResult_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x0001BA9C File Offset: 0x00019C9C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BaseWorker()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BaseWorker>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseWorker.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x0001BAE8 File Offset: 0x00019CE8
		// Note: this type is marked as 'beforefieldinit'.
		static BaseWorker()
		{
			Il2CppClassPointerStore<BaseWorker>.NativeClassPtr = IL2CPP.GetIl2CppClass("ACTk.Runtime.dll", "CodeStage.AntiCheat.Genuine.CodeHash", "BaseWorker");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BaseWorker>.NativeClassPtr);
			BaseWorker.NativeFieldInfoPtr_field_Private_HashGeneratorResult_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseWorker>.NativeClassPtr, "<Result>k__BackingField");
			BaseWorker.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseWorker>.NativeClassPtr, "<IsBusy>k__BackingField");
			BaseWorker.NativeMethodInfoPtr_get_Result_Public_get_HashGeneratorResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseWorker>.NativeClassPtr, 100664176);
			BaseWorker.NativeMethodInfoPtr_set_Result_Private_set_Void_HashGeneratorResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseWorker>.NativeClassPtr, 100664177);
			BaseWorker.NativeMethodInfoPtr_get_IsBusy_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseWorker>.NativeClassPtr, 100664178);
			BaseWorker.NativeMethodInfoPtr_set_IsBusy_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseWorker>.NativeClassPtr, 100664179);
			BaseWorker.NativeMethodInfoPtr_Execute_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseWorker>.NativeClassPtr, 100664180);
			BaseWorker.NativeMethodInfoPtr_Complete_Protected_Virtual_New_Void_HashGeneratorResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseWorker>.NativeClassPtr, 100664181);
			BaseWorker.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseWorker>.NativeClassPtr, 100664182);
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x0000222C File Offset: 0x0000042C
		public BaseWorker(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600047B RID: 1147 RVA: 0x0001BBCC File Offset: 0x00019DCC
		// (set) Token: 0x0600047C RID: 1148 RVA: 0x0001BC00 File Offset: 0x00019E00
		public unsafe HashGeneratorResult field_Private_HashGeneratorResult_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseWorker.NativeFieldInfoPtr_field_Private_HashGeneratorResult_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashGeneratorResult>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseWorker.NativeFieldInfoPtr_field_Private_HashGeneratorResult_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x0600047D RID: 1149 RVA: 0x0001BC28 File Offset: 0x00019E28
		// (set) Token: 0x0600047E RID: 1150 RVA: 0x0001BC50 File Offset: 0x00019E50
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseWorker.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseWorker.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x040004BB RID: 1211
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_HashGeneratorResult_0;

		// Token: 0x040004BC RID: 1212
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x040004BD RID: 1213
		private static readonly IntPtr NativeMethodInfoPtr_get_Result_Public_get_HashGeneratorResult_0;

		// Token: 0x040004BE RID: 1214
		private static readonly IntPtr NativeMethodInfoPtr_set_Result_Private_set_Void_HashGeneratorResult_0;

		// Token: 0x040004BF RID: 1215
		private static readonly IntPtr NativeMethodInfoPtr_get_IsBusy_Public_get_Boolean_0;

		// Token: 0x040004C0 RID: 1216
		private static readonly IntPtr NativeMethodInfoPtr_set_IsBusy_Private_set_Void_Boolean_0;

		// Token: 0x040004C1 RID: 1217
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Virtual_New_Void_0;

		// Token: 0x040004C2 RID: 1218
		private static readonly IntPtr NativeMethodInfoPtr_Complete_Protected_Virtual_New_Void_HashGeneratorResult_0;

		// Token: 0x040004C3 RID: 1219
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}

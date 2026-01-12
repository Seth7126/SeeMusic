using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.InteropServices;

namespace Il2CppMono.Btls
{
	// Token: 0x02000077 RID: 119
	public class MonoBtlsObject : Object
	{
		// Token: 0x06000472 RID: 1138 RVA: 0x000176C0 File Offset: 0x000158C0
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsObject(MonoBtlsObject.MonoBtlsHandle handle)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoBtlsObject>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handle);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsObject.NativeMethodInfoPtr__ctor_Internal_Void_MonoBtlsHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000473 RID: 1139 RVA: 0x00017724 File Offset: 0x00015924
		public unsafe MonoBtlsObject.MonoBtlsHandle Handle
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 563560, RefRangeEnd = 563572, XrefRangeStart = 563559, XrefRangeEnd = 563560, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsObject.NativeMethodInfoPtr_get_Handle_Internal_get_MonoBtlsHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBtlsObject.MonoBtlsHandle>(intPtr3) : null;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000474 RID: 1140 RVA: 0x0001777C File Offset: 0x0001597C
		public unsafe bool IsValid
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsObject.NativeMethodInfoPtr_get_IsValid_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x000177CC File Offset: 0x000159CC
		[CallerCount(34)]
		[CachedScanResults(RefRangeStart = 563572, RefRangeEnd = 563606, XrefRangeStart = 563572, XrefRangeEnd = 563572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckThrow()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsObject.NativeMethodInfoPtr_CheckThrow_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x00017810 File Offset: 0x00015A10
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 563607, RefRangeEnd = 563609, XrefRangeStart = 563606, XrefRangeEnd = 563607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Exception SetException(Exception ex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ex);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsObject.NativeMethodInfoPtr_SetException_Protected_Exception_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
			}
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x00017880 File Offset: 0x00015A80
		[CallerCount(25)]
		[CachedScanResults(RefRangeStart = 563610, RefRangeEnd = 563635, XrefRangeStart = 563609, XrefRangeEnd = 563610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckError(bool ok, string callerName = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ok;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(callerName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsObject.NativeMethodInfoPtr_CheckError_Protected_Void_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x000178EC File Offset: 0x00015AEC
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 563636, RefRangeEnd = 563651, XrefRangeStart = 563635, XrefRangeEnd = 563636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckError(int ret, string callerName = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ret;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(callerName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsObject.NativeMethodInfoPtr_CheckError_Protected_Void_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x00017958 File Offset: 0x00015B58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 563655, RefRangeEnd = 563656, XrefRangeStart = 563651, XrefRangeEnd = 563655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckLastError(string callerName = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(callerName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsObject.NativeMethodInfoPtr_CheckLastError_FamOrAssem_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x000179B4 File Offset: 0x00015BB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 563656, XrefRangeEnd = 563658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void mono_btls_free(IntPtr data)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref data;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsObject.NativeMethodInfoPtr_mono_btls_free_Private_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x000179FC File Offset: 0x00015BFC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 563660, RefRangeEnd = 563662, XrefRangeStart = 563658, XrefRangeEnd = 563660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FreeDataPtr(IntPtr data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref data;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsObject.NativeMethodInfoPtr_FreeDataPtr_Protected_Void_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x00017A50 File Offset: 0x00015C50
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Close()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonoBtlsObject.NativeMethodInfoPtr_Close_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x00017AA0 File Offset: 0x00015CA0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 563668, RefRangeEnd = 563670, XrefRangeStart = 563662, XrefRangeEnd = 563668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsObject.NativeMethodInfoPtr_Dispose_Protected_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x00017AF4 File Offset: 0x00015CF4
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 563675, RefRangeEnd = 563686, XrefRangeStart = 563670, XrefRangeEnd = 563675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsObject.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x00017B38 File Offset: 0x00015D38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 563686, XrefRangeEnd = 563690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonoBtlsObject.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x00017B88 File Offset: 0x00015D88
		// Note: this type is marked as 'beforefieldinit'.
		static MonoBtlsObject()
		{
			Il2CppClassPointerStore<MonoBtlsObject>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Mono.Btls", "MonoBtlsObject");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoBtlsObject>.NativeClassPtr);
			MonoBtlsObject.NativeFieldInfoPtr_handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsObject>.NativeClassPtr, "handle");
			MonoBtlsObject.NativeFieldInfoPtr_lastError = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsObject>.NativeClassPtr, "lastError");
			MonoBtlsObject.NativeMethodInfoPtr__ctor_Internal_Void_MonoBtlsHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsObject>.NativeClassPtr, 100663762);
			MonoBtlsObject.NativeMethodInfoPtr_get_Handle_Internal_get_MonoBtlsHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsObject>.NativeClassPtr, 100663763);
			MonoBtlsObject.NativeMethodInfoPtr_get_IsValid_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsObject>.NativeClassPtr, 100663764);
			MonoBtlsObject.NativeMethodInfoPtr_CheckThrow_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsObject>.NativeClassPtr, 100663765);
			MonoBtlsObject.NativeMethodInfoPtr_SetException_Protected_Exception_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsObject>.NativeClassPtr, 100663766);
			MonoBtlsObject.NativeMethodInfoPtr_CheckError_Protected_Void_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsObject>.NativeClassPtr, 100663767);
			MonoBtlsObject.NativeMethodInfoPtr_CheckError_Protected_Void_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsObject>.NativeClassPtr, 100663768);
			MonoBtlsObject.NativeMethodInfoPtr_CheckLastError_FamOrAssem_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsObject>.NativeClassPtr, 100663769);
			MonoBtlsObject.NativeMethodInfoPtr_mono_btls_free_Private_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsObject>.NativeClassPtr, 100663770);
			MonoBtlsObject.NativeMethodInfoPtr_FreeDataPtr_Protected_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsObject>.NativeClassPtr, 100663771);
			MonoBtlsObject.NativeMethodInfoPtr_Close_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsObject>.NativeClassPtr, 100663772);
			MonoBtlsObject.NativeMethodInfoPtr_Dispose_Protected_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsObject>.NativeClassPtr, 100663773);
			MonoBtlsObject.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsObject>.NativeClassPtr, 100663774);
			MonoBtlsObject.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsObject>.NativeClassPtr, 100663775);
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x0000257C File Offset: 0x0000077C
		public MonoBtlsObject(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000482 RID: 1154 RVA: 0x00017CF8 File Offset: 0x00015EF8
		// (set) Token: 0x06000483 RID: 1155 RVA: 0x00017D2C File Offset: 0x00015F2C
		public unsafe MonoBtlsObject.MonoBtlsHandle handle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsObject.NativeFieldInfoPtr_handle);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MonoBtlsObject.MonoBtlsHandle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsObject.NativeFieldInfoPtr_handle), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000484 RID: 1156 RVA: 0x00017D54 File Offset: 0x00015F54
		// (set) Token: 0x06000485 RID: 1157 RVA: 0x00017D88 File Offset: 0x00015F88
		public unsafe Exception lastError
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsObject.NativeFieldInfoPtr_lastError);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsObject.NativeFieldInfoPtr_lastError), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040002F6 RID: 758
		private static readonly IntPtr NativeFieldInfoPtr_handle;

		// Token: 0x040002F7 RID: 759
		private static readonly IntPtr NativeFieldInfoPtr_lastError;

		// Token: 0x040002F8 RID: 760
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_MonoBtlsHandle_0;

		// Token: 0x040002F9 RID: 761
		private static readonly IntPtr NativeMethodInfoPtr_get_Handle_Internal_get_MonoBtlsHandle_0;

		// Token: 0x040002FA RID: 762
		private static readonly IntPtr NativeMethodInfoPtr_get_IsValid_Public_get_Boolean_0;

		// Token: 0x040002FB RID: 763
		private static readonly IntPtr NativeMethodInfoPtr_CheckThrow_Protected_Void_0;

		// Token: 0x040002FC RID: 764
		private static readonly IntPtr NativeMethodInfoPtr_SetException_Protected_Exception_Exception_0;

		// Token: 0x040002FD RID: 765
		private static readonly IntPtr NativeMethodInfoPtr_CheckError_Protected_Void_Boolean_String_0;

		// Token: 0x040002FE RID: 766
		private static readonly IntPtr NativeMethodInfoPtr_CheckError_Protected_Void_Int32_String_0;

		// Token: 0x040002FF RID: 767
		private static readonly IntPtr NativeMethodInfoPtr_CheckLastError_FamOrAssem_Void_String_0;

		// Token: 0x04000300 RID: 768
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_free_Private_Static_Void_IntPtr_0;

		// Token: 0x04000301 RID: 769
		private static readonly IntPtr NativeMethodInfoPtr_FreeDataPtr_Protected_Void_IntPtr_0;

		// Token: 0x04000302 RID: 770
		private static readonly IntPtr NativeMethodInfoPtr_Close_Protected_Virtual_New_Void_0;

		// Token: 0x04000303 RID: 771
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Void_Boolean_0;

		// Token: 0x04000304 RID: 772
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000305 RID: 773
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x02000078 RID: 120
		public class MonoBtlsHandle : SafeHandle
		{
			// Token: 0x06000486 RID: 1158 RVA: 0x00017DB0 File Offset: 0x00015FB0
			[CallerCount(38)]
			[CachedScanResults(RefRangeStart = 563518, RefRangeEnd = 563556, XrefRangeStart = 563517, XrefRangeEnd = 563518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MonoBtlsHandle(IntPtr handle, bool ownsHandle)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoBtlsObject.MonoBtlsHandle>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref handle;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ownsHandle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsObject.MonoBtlsHandle.NativeMethodInfoPtr__ctor_Internal_Void_IntPtr_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000140 RID: 320
			// (get) Token: 0x06000487 RID: 1159 RVA: 0x00017E20 File Offset: 0x00016020
			public unsafe override bool IsInvalid
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 563556, XrefRangeEnd = 563559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonoBtlsObject.MonoBtlsHandle.NativeMethodInfoPtr_get_IsInvalid_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000488 RID: 1160 RVA: 0x00017E7C File Offset: 0x0001607C
			// Note: this type is marked as 'beforefieldinit'.
			static MonoBtlsHandle()
			{
				Il2CppClassPointerStore<MonoBtlsObject.MonoBtlsHandle>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MonoBtlsObject>.NativeClassPtr, "MonoBtlsHandle");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoBtlsObject.MonoBtlsHandle>.NativeClassPtr);
				MonoBtlsObject.MonoBtlsHandle.NativeMethodInfoPtr__ctor_Internal_Void_IntPtr_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsObject.MonoBtlsHandle>.NativeClassPtr, 100663776);
				MonoBtlsObject.MonoBtlsHandle.NativeMethodInfoPtr_get_IsInvalid_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsObject.MonoBtlsHandle>.NativeClassPtr, 100663777);
			}

			// Token: 0x06000489 RID: 1161 RVA: 0x00017ECF File Offset: 0x000160CF
			public MonoBtlsHandle(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000306 RID: 774
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IntPtr_Boolean_0;

			// Token: 0x04000307 RID: 775
			private static readonly IntPtr NativeMethodInfoPtr_get_IsInvalid_Public_Virtual_get_Boolean_0;
		}
	}
}

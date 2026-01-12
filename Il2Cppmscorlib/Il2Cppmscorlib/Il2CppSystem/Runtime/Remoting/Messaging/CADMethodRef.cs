using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Runtime.Remoting.Messaging
{
	// Token: 0x02000485 RID: 1157
	[Serializable]
	public class CADMethodRef : Object
	{
		// Token: 0x060037F7 RID: 14327 RVA: 0x001366E4 File Offset: 0x001348E4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1324549, RefRangeEnd = 1324552, XrefRangeStart = 1324535, XrefRangeEnd = 1324549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<Type> GetTypes(Il2CppStringArray typeArray)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeArray);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CADMethodRef.NativeMethodInfoPtr_GetTypes_Private_Il2CppReferenceArray_1_Type_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr3) : null;
			}
		}

		// Token: 0x060037F8 RID: 14328 RVA: 0x00136754 File Offset: 0x00134954
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1324578, RefRangeEnd = 1324580, XrefRangeStart = 1324552, XrefRangeEnd = 1324578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MethodBase Resolve()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CADMethodRef.NativeMethodInfoPtr_Resolve_Public_MethodBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodBase>(intPtr3) : null;
		}

		// Token: 0x060037F9 RID: 14329 RVA: 0x001367AC File Offset: 0x001349AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1324600, RefRangeEnd = 1324601, XrefRangeStart = 1324580, XrefRangeEnd = 1324600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CADMethodRef(IMethodMessage msg)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CADMethodRef>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(msg);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CADMethodRef.NativeMethodInfoPtr__ctor_Public_Void_IMethodMessage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060037FA RID: 14330 RVA: 0x00136810 File Offset: 0x00134A10
		// Note: this type is marked as 'beforefieldinit'.
		static CADMethodRef()
		{
			Il2CppClassPointerStore<CADMethodRef>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Messaging", "CADMethodRef");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CADMethodRef>.NativeClassPtr);
			CADMethodRef.NativeFieldInfoPtr_ctor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CADMethodRef>.NativeClassPtr, "ctor");
			CADMethodRef.NativeFieldInfoPtr_typeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CADMethodRef>.NativeClassPtr, "typeName");
			CADMethodRef.NativeFieldInfoPtr_methodName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CADMethodRef>.NativeClassPtr, "methodName");
			CADMethodRef.NativeFieldInfoPtr_param_names = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CADMethodRef>.NativeClassPtr, "param_names");
			CADMethodRef.NativeFieldInfoPtr_generic_arg_names = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CADMethodRef>.NativeClassPtr, "generic_arg_names");
			CADMethodRef.NativeMethodInfoPtr_GetTypes_Private_Il2CppReferenceArray_1_Type_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CADMethodRef>.NativeClassPtr, 100671083);
			CADMethodRef.NativeMethodInfoPtr_Resolve_Public_MethodBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CADMethodRef>.NativeClassPtr, 100671084);
			CADMethodRef.NativeMethodInfoPtr__ctor_Public_Void_IMethodMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CADMethodRef>.NativeClassPtr, 100671085);
		}

		// Token: 0x060037FB RID: 14331 RVA: 0x0000215C File Offset: 0x0000035C
		public CADMethodRef(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C90 RID: 3216
		// (get) Token: 0x060037FC RID: 14332 RVA: 0x001368E0 File Offset: 0x00134AE0
		// (set) Token: 0x060037FD RID: 14333 RVA: 0x00136908 File Offset: 0x00134B08
		public unsafe bool ctor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CADMethodRef.NativeFieldInfoPtr_ctor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CADMethodRef.NativeFieldInfoPtr_ctor)) = value;
			}
		}

		// Token: 0x17000C91 RID: 3217
		// (get) Token: 0x060037FE RID: 14334 RVA: 0x0013692C File Offset: 0x00134B2C
		// (set) Token: 0x060037FF RID: 14335 RVA: 0x00136955 File Offset: 0x00134B55
		public unsafe string typeName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CADMethodRef.NativeFieldInfoPtr_typeName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CADMethodRef.NativeFieldInfoPtr_typeName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000C92 RID: 3218
		// (get) Token: 0x06003800 RID: 14336 RVA: 0x0013697C File Offset: 0x00134B7C
		// (set) Token: 0x06003801 RID: 14337 RVA: 0x001369A5 File Offset: 0x00134BA5
		public unsafe string methodName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CADMethodRef.NativeFieldInfoPtr_methodName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CADMethodRef.NativeFieldInfoPtr_methodName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000C93 RID: 3219
		// (get) Token: 0x06003802 RID: 14338 RVA: 0x001369CC File Offset: 0x00134BCC
		// (set) Token: 0x06003803 RID: 14339 RVA: 0x00136A00 File Offset: 0x00134C00
		public unsafe Il2CppStringArray param_names
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CADMethodRef.NativeFieldInfoPtr_param_names);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CADMethodRef.NativeFieldInfoPtr_param_names), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C94 RID: 3220
		// (get) Token: 0x06003804 RID: 14340 RVA: 0x00136A28 File Offset: 0x00134C28
		// (set) Token: 0x06003805 RID: 14341 RVA: 0x00136A5C File Offset: 0x00134C5C
		public unsafe Il2CppStringArray generic_arg_names
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CADMethodRef.NativeFieldInfoPtr_generic_arg_names);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CADMethodRef.NativeFieldInfoPtr_generic_arg_names), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400301D RID: 12317
		private static readonly IntPtr NativeFieldInfoPtr_ctor;

		// Token: 0x0400301E RID: 12318
		private static readonly IntPtr NativeFieldInfoPtr_typeName;

		// Token: 0x0400301F RID: 12319
		private static readonly IntPtr NativeFieldInfoPtr_methodName;

		// Token: 0x04003020 RID: 12320
		private static readonly IntPtr NativeFieldInfoPtr_param_names;

		// Token: 0x04003021 RID: 12321
		private static readonly IntPtr NativeFieldInfoPtr_generic_arg_names;

		// Token: 0x04003022 RID: 12322
		private static readonly IntPtr NativeMethodInfoPtr_GetTypes_Private_Il2CppReferenceArray_1_Type_Il2CppStringArray_0;

		// Token: 0x04003023 RID: 12323
		private static readonly IntPtr NativeMethodInfoPtr_Resolve_Public_MethodBase_0;

		// Token: 0x04003024 RID: 12324
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IMethodMessage_0;
	}
}

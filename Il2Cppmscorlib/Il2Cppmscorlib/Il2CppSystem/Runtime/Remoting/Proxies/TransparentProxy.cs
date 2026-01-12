using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMono;
using Il2CppSystem.Runtime.Remoting.Contexts;

namespace Il2CppSystem.Runtime.Remoting.Proxies
{
	// Token: 0x02000442 RID: 1090
	public class TransparentProxy : Object
	{
		// Token: 0x06003540 RID: 13632 RVA: 0x0012A0F0 File Offset: 0x001282F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1321501, XrefRangeEnd = 1321509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RuntimeType GetProxyType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransparentProxy.NativeMethodInfoPtr_GetProxyType_Internal_RuntimeType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RuntimeType>(intPtr3) : null;
		}

		// Token: 0x17000BBC RID: 3004
		// (get) Token: 0x06003541 RID: 13633 RVA: 0x0012A148 File Offset: 0x00128348
		public unsafe bool IsContextBoundObject
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1321509, XrefRangeEnd = 1321518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransparentProxy.NativeMethodInfoPtr_get_IsContextBoundObject_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000BBD RID: 3005
		// (get) Token: 0x06003542 RID: 13634 RVA: 0x0012A198 File Offset: 0x00128398
		public unsafe Context TargetContext
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransparentProxy.NativeMethodInfoPtr_get_TargetContext_Private_get_Context_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Context>(intPtr3) : null;
			}
		}

		// Token: 0x06003543 RID: 13635 RVA: 0x0012A1F0 File Offset: 0x001283F0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1321527, RefRangeEnd = 1321529, XrefRangeStart = 1321518, XrefRangeEnd = 1321527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool InCurrentContext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransparentProxy.NativeMethodInfoPtr_InCurrentContext_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003544 RID: 13636 RVA: 0x0012A240 File Offset: 0x00128440
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1321529, XrefRangeEnd = 1321558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object LoadRemoteFieldNew(IntPtr classPtr, IntPtr fieldPtr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref classPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fieldPtr;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransparentProxy.NativeMethodInfoPtr_LoadRemoteFieldNew_Internal_Object_IntPtr_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06003545 RID: 13637 RVA: 0x0012A2BC File Offset: 0x001284BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1321558, XrefRangeEnd = 1321589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StoreRemoteField(IntPtr classPtr, IntPtr fieldPtr, Object arg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref classPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fieldPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransparentProxy.NativeMethodInfoPtr_StoreRemoteField_Internal_Void_IntPtr_IntPtr_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003546 RID: 13638 RVA: 0x0012A33C File Offset: 0x0012853C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TransparentProxy()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TransparentProxy>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TransparentProxy.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003547 RID: 13639 RVA: 0x0012A388 File Offset: 0x00128588
		// Note: this type is marked as 'beforefieldinit'.
		static TransparentProxy()
		{
			Il2CppClassPointerStore<TransparentProxy>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Proxies", "TransparentProxy");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TransparentProxy>.NativeClassPtr);
			TransparentProxy.NativeFieldInfoPtr__rp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TransparentProxy>.NativeClassPtr, "_rp");
			TransparentProxy.NativeFieldInfoPtr__class = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TransparentProxy>.NativeClassPtr, "_class");
			TransparentProxy.NativeFieldInfoPtr__custom_type_info = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TransparentProxy>.NativeClassPtr, "_custom_type_info");
			TransparentProxy.NativeMethodInfoPtr_GetProxyType_Internal_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransparentProxy>.NativeClassPtr, 100670783);
			TransparentProxy.NativeMethodInfoPtr_get_IsContextBoundObject_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransparentProxy>.NativeClassPtr, 100670784);
			TransparentProxy.NativeMethodInfoPtr_get_TargetContext_Private_get_Context_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransparentProxy>.NativeClassPtr, 100670785);
			TransparentProxy.NativeMethodInfoPtr_InCurrentContext_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransparentProxy>.NativeClassPtr, 100670786);
			TransparentProxy.NativeMethodInfoPtr_LoadRemoteFieldNew_Internal_Object_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransparentProxy>.NativeClassPtr, 100670787);
			TransparentProxy.NativeMethodInfoPtr_StoreRemoteField_Internal_Void_IntPtr_IntPtr_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransparentProxy>.NativeClassPtr, 100670788);
			TransparentProxy.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TransparentProxy>.NativeClassPtr, 100670789);
		}

		// Token: 0x06003548 RID: 13640 RVA: 0x0000215C File Offset: 0x0000035C
		public TransparentProxy(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000BB9 RID: 3001
		// (get) Token: 0x06003549 RID: 13641 RVA: 0x0012A480 File Offset: 0x00128680
		// (set) Token: 0x0600354A RID: 13642 RVA: 0x0012A4B4 File Offset: 0x001286B4
		public unsafe RealProxy _rp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TransparentProxy.NativeFieldInfoPtr__rp);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RealProxy>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TransparentProxy.NativeFieldInfoPtr__rp), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BBA RID: 3002
		// (get) Token: 0x0600354B RID: 13643 RVA: 0x0012A4DC File Offset: 0x001286DC
		// (set) Token: 0x0600354C RID: 13644 RVA: 0x0012A504 File Offset: 0x00128704
		public unsafe RuntimeRemoteClassHandle _class
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TransparentProxy.NativeFieldInfoPtr__class);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TransparentProxy.NativeFieldInfoPtr__class)) = value;
			}
		}

		// Token: 0x17000BBB RID: 3003
		// (get) Token: 0x0600354D RID: 13645 RVA: 0x0012A528 File Offset: 0x00128728
		// (set) Token: 0x0600354E RID: 13646 RVA: 0x0012A550 File Offset: 0x00128750
		public unsafe bool _custom_type_info
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TransparentProxy.NativeFieldInfoPtr__custom_type_info);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TransparentProxy.NativeFieldInfoPtr__custom_type_info)) = value;
			}
		}

		// Token: 0x04002E6B RID: 11883
		private static readonly IntPtr NativeFieldInfoPtr__rp;

		// Token: 0x04002E6C RID: 11884
		private static readonly IntPtr NativeFieldInfoPtr__class;

		// Token: 0x04002E6D RID: 11885
		private static readonly IntPtr NativeFieldInfoPtr__custom_type_info;

		// Token: 0x04002E6E RID: 11886
		private static readonly IntPtr NativeMethodInfoPtr_GetProxyType_Internal_RuntimeType_0;

		// Token: 0x04002E6F RID: 11887
		private static readonly IntPtr NativeMethodInfoPtr_get_IsContextBoundObject_Private_get_Boolean_0;

		// Token: 0x04002E70 RID: 11888
		private static readonly IntPtr NativeMethodInfoPtr_get_TargetContext_Private_get_Context_0;

		// Token: 0x04002E71 RID: 11889
		private static readonly IntPtr NativeMethodInfoPtr_InCurrentContext_Private_Boolean_0;

		// Token: 0x04002E72 RID: 11890
		private static readonly IntPtr NativeMethodInfoPtr_LoadRemoteFieldNew_Internal_Object_IntPtr_IntPtr_0;

		// Token: 0x04002E73 RID: 11891
		private static readonly IntPtr NativeMethodInfoPtr_StoreRemoteField_Internal_Void_IntPtr_IntPtr_Object_0;

		// Token: 0x04002E74 RID: 11892
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}

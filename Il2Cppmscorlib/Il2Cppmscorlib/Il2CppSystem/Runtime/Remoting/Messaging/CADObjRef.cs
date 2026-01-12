using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.Remoting.Messaging
{
	// Token: 0x02000484 RID: 1156
	public class CADObjRef : Object
	{
		// Token: 0x060037EE RID: 14318 RVA: 0x001364E8 File Offset: 0x001346E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1324531, XrefRangeEnd = 1324535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CADObjRef(ObjRef o, int sourceDomain)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CADObjRef>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sourceDomain;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CADObjRef.NativeMethodInfoPtr__ctor_Public_Void_ObjRef_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060037EF RID: 14319 RVA: 0x00136560 File Offset: 0x00134760
		// Note: this type is marked as 'beforefieldinit'.
		static CADObjRef()
		{
			Il2CppClassPointerStore<CADObjRef>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Messaging", "CADObjRef");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CADObjRef>.NativeClassPtr);
			CADObjRef.NativeFieldInfoPtr_objref = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CADObjRef>.NativeClassPtr, "objref");
			CADObjRef.NativeFieldInfoPtr_SourceDomain = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CADObjRef>.NativeClassPtr, "SourceDomain");
			CADObjRef.NativeFieldInfoPtr_TypeInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CADObjRef>.NativeClassPtr, "TypeInfo");
			CADObjRef.NativeMethodInfoPtr__ctor_Public_Void_ObjRef_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CADObjRef>.NativeClassPtr, 100671082);
		}

		// Token: 0x060037F0 RID: 14320 RVA: 0x0000215C File Offset: 0x0000035C
		public CADObjRef(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C8D RID: 3213
		// (get) Token: 0x060037F1 RID: 14321 RVA: 0x001365E0 File Offset: 0x001347E0
		// (set) Token: 0x060037F2 RID: 14322 RVA: 0x00136614 File Offset: 0x00134814
		public unsafe ObjRef objref
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CADObjRef.NativeFieldInfoPtr_objref);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjRef>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CADObjRef.NativeFieldInfoPtr_objref), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C8E RID: 3214
		// (get) Token: 0x060037F3 RID: 14323 RVA: 0x0013663C File Offset: 0x0013483C
		// (set) Token: 0x060037F4 RID: 14324 RVA: 0x00136664 File Offset: 0x00134864
		public unsafe int SourceDomain
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CADObjRef.NativeFieldInfoPtr_SourceDomain);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CADObjRef.NativeFieldInfoPtr_SourceDomain)) = value;
			}
		}

		// Token: 0x17000C8F RID: 3215
		// (get) Token: 0x060037F5 RID: 14325 RVA: 0x00136688 File Offset: 0x00134888
		// (set) Token: 0x060037F6 RID: 14326 RVA: 0x001366BC File Offset: 0x001348BC
		public unsafe Il2CppStructArray<byte> TypeInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CADObjRef.NativeFieldInfoPtr_TypeInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CADObjRef.NativeFieldInfoPtr_TypeInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003019 RID: 12313
		private static readonly IntPtr NativeFieldInfoPtr_objref;

		// Token: 0x0400301A RID: 12314
		private static readonly IntPtr NativeFieldInfoPtr_SourceDomain;

		// Token: 0x0400301B RID: 12315
		private static readonly IntPtr NativeFieldInfoPtr_TypeInfo;

		// Token: 0x0400301C RID: 12316
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ObjRef_Int32_0;
	}
}

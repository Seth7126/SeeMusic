using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.Serialization
{
	// Token: 0x020004C7 RID: 1223
	[Serializable]
	public class FixupHolder : Object
	{
		// Token: 0x06003B6C RID: 15212 RVA: 0x00147EDC File Offset: 0x001460DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1328185, RefRangeEnd = 1328186, XrefRangeStart = 1328183, XrefRangeEnd = 1328185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FixupHolder(long id, Object fixupInfo, int fixupType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FixupHolder>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fixupInfo);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fixupType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FixupHolder.NativeMethodInfoPtr__ctor_Internal_Void_Int64_Object_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003B6D RID: 15213 RVA: 0x00147F64 File Offset: 0x00146164
		// Note: this type is marked as 'beforefieldinit'.
		static FixupHolder()
		{
			Il2CppClassPointerStore<FixupHolder>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization", "FixupHolder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FixupHolder>.NativeClassPtr);
			FixupHolder.NativeFieldInfoPtr_m_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FixupHolder>.NativeClassPtr, "m_id");
			FixupHolder.NativeFieldInfoPtr_m_fixupInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FixupHolder>.NativeClassPtr, "m_fixupInfo");
			FixupHolder.NativeFieldInfoPtr_m_fixupType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FixupHolder>.NativeClassPtr, "m_fixupType");
			FixupHolder.NativeMethodInfoPtr__ctor_Internal_Void_Int64_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FixupHolder>.NativeClassPtr, 100671509);
		}

		// Token: 0x06003B6E RID: 15214 RVA: 0x0000215C File Offset: 0x0000035C
		public FixupHolder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000DC0 RID: 3520
		// (get) Token: 0x06003B6F RID: 15215 RVA: 0x00147FE4 File Offset: 0x001461E4
		// (set) Token: 0x06003B70 RID: 15216 RVA: 0x0014800C File Offset: 0x0014620C
		public unsafe long m_id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FixupHolder.NativeFieldInfoPtr_m_id);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FixupHolder.NativeFieldInfoPtr_m_id)) = value;
			}
		}

		// Token: 0x17000DC1 RID: 3521
		// (get) Token: 0x06003B71 RID: 15217 RVA: 0x00148030 File Offset: 0x00146230
		// (set) Token: 0x06003B72 RID: 15218 RVA: 0x00148064 File Offset: 0x00146264
		public unsafe Object m_fixupInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FixupHolder.NativeFieldInfoPtr_m_fixupInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FixupHolder.NativeFieldInfoPtr_m_fixupInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DC2 RID: 3522
		// (get) Token: 0x06003B73 RID: 15219 RVA: 0x0014808C File Offset: 0x0014628C
		// (set) Token: 0x06003B74 RID: 15220 RVA: 0x001480B4 File Offset: 0x001462B4
		public unsafe int m_fixupType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FixupHolder.NativeFieldInfoPtr_m_fixupType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FixupHolder.NativeFieldInfoPtr_m_fixupType)) = value;
			}
		}

		// Token: 0x04003266 RID: 12902
		private static readonly IntPtr NativeFieldInfoPtr_m_id;

		// Token: 0x04003267 RID: 12903
		private static readonly IntPtr NativeFieldInfoPtr_m_fixupInfo;

		// Token: 0x04003268 RID: 12904
		private static readonly IntPtr NativeFieldInfoPtr_m_fixupType;

		// Token: 0x04003269 RID: 12905
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int64_Object_Int32_0;
	}
}

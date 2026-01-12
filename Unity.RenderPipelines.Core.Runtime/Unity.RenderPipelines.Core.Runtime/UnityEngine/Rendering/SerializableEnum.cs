using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x020000C0 RID: 192
	[Serializable]
	public class SerializableEnum : Object
	{
		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000914 RID: 2324 RVA: 0x0002BB30 File Offset: 0x00029D30
		// (set) Token: 0x06000915 RID: 2325 RVA: 0x0002BB7C File Offset: 0x00029D7C
		public unsafe Enum value
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 929122, XrefRangeEnd = 929126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializableEnum.NativeMethodInfoPtr_get_value_Public_get_Enum_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Enum(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 929126, XrefRangeEnd = 929128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializableEnum.NativeMethodInfoPtr_set_value_Public_set_Void_Enum_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000916 RID: 2326 RVA: 0x0002BBDC File Offset: 0x00029DDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 929128, XrefRangeEnd = 929137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SerializableEnum(Type enumType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SerializableEnum>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(enumType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializableEnum.NativeMethodInfoPtr__ctor_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000917 RID: 2327 RVA: 0x0002BC40 File Offset: 0x00029E40
		// Note: this type is marked as 'beforefieldinit'.
		static SerializableEnum()
		{
			Il2CppClassPointerStore<SerializableEnum>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "SerializableEnum");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SerializableEnum>.NativeClassPtr);
			SerializableEnum.NativeFieldInfoPtr_m_EnumValueAsString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializableEnum>.NativeClassPtr, "m_EnumValueAsString");
			SerializableEnum.NativeFieldInfoPtr_m_EnumType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializableEnum>.NativeClassPtr, "m_EnumType");
			SerializableEnum.NativeMethodInfoPtr_get_value_Public_get_Enum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializableEnum>.NativeClassPtr, 100664197);
			SerializableEnum.NativeMethodInfoPtr_set_value_Public_set_Void_Enum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializableEnum>.NativeClassPtr, 100664198);
			SerializableEnum.NativeMethodInfoPtr__ctor_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializableEnum>.NativeClassPtr, 100664199);
		}

		// Token: 0x06000918 RID: 2328 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public SerializableEnum(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000919 RID: 2329 RVA: 0x0002BCD4 File Offset: 0x00029ED4
		// (set) Token: 0x0600091A RID: 2330 RVA: 0x0002BCFD File Offset: 0x00029EFD
		public unsafe string m_EnumValueAsString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializableEnum.NativeFieldInfoPtr_m_EnumValueAsString);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializableEnum.NativeFieldInfoPtr_m_EnumValueAsString), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x0600091B RID: 2331 RVA: 0x0002BD24 File Offset: 0x00029F24
		// (set) Token: 0x0600091C RID: 2332 RVA: 0x0002BD58 File Offset: 0x00029F58
		public unsafe Type m_EnumType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializableEnum.NativeFieldInfoPtr_m_EnumType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializableEnum.NativeFieldInfoPtr_m_EnumType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000695 RID: 1685
		private static readonly IntPtr NativeFieldInfoPtr_m_EnumValueAsString;

		// Token: 0x04000696 RID: 1686
		private static readonly IntPtr NativeFieldInfoPtr_m_EnumType;

		// Token: 0x04000697 RID: 1687
		private static readonly IntPtr NativeMethodInfoPtr_get_value_Public_get_Enum_0;

		// Token: 0x04000698 RID: 1688
		private static readonly IntPtr NativeMethodInfoPtr_set_value_Public_set_Void_Enum_0;

		// Token: 0x04000699 RID: 1689
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_0;
	}
}

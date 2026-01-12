using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace Namotion.Reflection
{
	// Token: 0x0200002F RID: 47
	public static class PropertyReader : Object
	{
		// Token: 0x06000184 RID: 388 RVA: 0x00009228 File Offset: 0x00007428
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1144710, RefRangeEnd = 1144711, XrefRangeStart = 1144691, XrefRangeEnd = 1144710, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IPropertyReader Create(Type objectType, Type valueType, PropertyInfo propertyInfo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(valueType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(propertyInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PropertyReader.NativeMethodInfoPtr_Create_Public_Static_IPropertyReader_Type_Type_PropertyInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IPropertyReader>(intPtr3) : null;
		}

		// Token: 0x06000185 RID: 389 RVA: 0x000092B8 File Offset: 0x000074B8
		// Note: this type is marked as 'beforefieldinit'.
		static PropertyReader()
		{
			Il2CppClassPointerStore<PropertyReader>.NativeClassPtr = IL2CPP.GetIl2CppClass("Namotion.Reflection.dll", "Namotion.Reflection", "PropertyReader");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PropertyReader>.NativeClassPtr);
			PropertyReader.NativeFieldInfoPtr_GenericTypeDefinition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PropertyReader>.NativeClassPtr, "GenericTypeDefinition");
			PropertyReader.NativeMethodInfoPtr_Create_Public_Static_IPropertyReader_Type_Type_PropertyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropertyReader>.NativeClassPtr, 100663459);
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00002BBC File Offset: 0x00000DBC
		public PropertyReader(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000187 RID: 391 RVA: 0x00009310 File Offset: 0x00007510
		// (set) Token: 0x06000188 RID: 392 RVA: 0x0000933B File Offset: 0x0000753B
		public unsafe static Type GenericTypeDefinition
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PropertyReader.NativeFieldInfoPtr_GenericTypeDefinition, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PropertyReader.NativeFieldInfoPtr_GenericTypeDefinition, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040000FA RID: 250
		private static readonly IntPtr NativeFieldInfoPtr_GenericTypeDefinition;

		// Token: 0x040000FB RID: 251
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_IPropertyReader_Type_Type_PropertyInfo_0;
	}
}

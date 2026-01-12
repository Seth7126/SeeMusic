using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace Namotion.Reflection
{
	// Token: 0x02000031 RID: 49
	public static class PropertyWriter : Object
	{
		// Token: 0x06000191 RID: 401 RVA: 0x000095EC File Offset: 0x000077EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1144736, RefRangeEnd = 1144737, XrefRangeStart = 1144717, XrefRangeEnd = 1144736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IPropertyWriter Create(Type objectType, Type valueType, PropertyInfo propertyInfo)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PropertyWriter.NativeMethodInfoPtr_Create_Public_Static_IPropertyWriter_Type_Type_PropertyInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IPropertyWriter>(intPtr3) : null;
		}

		// Token: 0x06000192 RID: 402 RVA: 0x0000967C File Offset: 0x0000787C
		// Note: this type is marked as 'beforefieldinit'.
		static PropertyWriter()
		{
			Il2CppClassPointerStore<PropertyWriter>.NativeClassPtr = IL2CPP.GetIl2CppClass("Namotion.Reflection.dll", "Namotion.Reflection", "PropertyWriter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PropertyWriter>.NativeClassPtr);
			PropertyWriter.NativeFieldInfoPtr_GenericTypeDefinition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PropertyWriter>.NativeClassPtr, "GenericTypeDefinition");
			PropertyWriter.NativeMethodInfoPtr_Create_Public_Static_IPropertyWriter_Type_Type_PropertyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropertyWriter>.NativeClassPtr, 100663463);
		}

		// Token: 0x06000193 RID: 403 RVA: 0x00002BBC File Offset: 0x00000DBC
		public PropertyWriter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000194 RID: 404 RVA: 0x000096D4 File Offset: 0x000078D4
		// (set) Token: 0x06000195 RID: 405 RVA: 0x000096FF File Offset: 0x000078FF
		public unsafe static Type GenericTypeDefinition
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PropertyWriter.NativeFieldInfoPtr_GenericTypeDefinition, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PropertyWriter.NativeFieldInfoPtr_GenericTypeDefinition, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000100 RID: 256
		private static readonly IntPtr NativeFieldInfoPtr_GenericTypeDefinition;

		// Token: 0x04000101 RID: 257
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_IPropertyWriter_Type_Type_PropertyInfo_0;
	}
}

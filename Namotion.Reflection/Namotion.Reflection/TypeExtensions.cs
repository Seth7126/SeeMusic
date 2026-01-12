using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Namotion.Reflection
{
	// Token: 0x02000035 RID: 53
	public static class TypeExtensions : Object
	{
		// Token: 0x060001A6 RID: 422 RVA: 0x00009CD4 File Offset: 0x00007ED4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1144766, RefRangeEnd = 1144768, XrefRangeStart = 1144764, XrefRangeEnd = 1144766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsAssignableToTypeName(this CachedType type, string typeName, TypeNameStyle typeNameStyle)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(typeName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref typeNameStyle;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeExtensions.NativeMethodInfoPtr_IsAssignableToTypeName_Public_Static_Boolean_CachedType_String_TypeNameStyle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x00009D58 File Offset: 0x00007F58
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 1144781, RefRangeEnd = 1144794, XrefRangeStart = 1144768, XrefRangeEnd = 1144781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsAssignableToTypeName(this Type type, string typeName, TypeNameStyle typeNameStyle)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(typeName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref typeNameStyle;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeExtensions.NativeMethodInfoPtr_IsAssignableToTypeName_Public_Static_Boolean_Type_String_TypeNameStyle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x00009DDC File Offset: 0x00007FDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1144794, XrefRangeEnd = 1144801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool InheritsFromTypeName(this Type type, string typeName, TypeNameStyle typeNameStyle)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(typeName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref typeNameStyle;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeExtensions.NativeMethodInfoPtr_InheritsFromTypeName_Public_Static_Boolean_Type_String_TypeNameStyle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x00009E60 File Offset: 0x00008060
		// Note: this type is marked as 'beforefieldinit'.
		static TypeExtensions()
		{
			Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Namotion.Reflection.dll", "Namotion.Reflection", "TypeExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr);
			TypeExtensions.NativeMethodInfoPtr_IsAssignableToTypeName_Public_Static_Boolean_CachedType_String_TypeNameStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr, 100663471);
			TypeExtensions.NativeMethodInfoPtr_IsAssignableToTypeName_Public_Static_Boolean_Type_String_TypeNameStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr, 100663472);
			TypeExtensions.NativeMethodInfoPtr_InheritsFromTypeName_Public_Static_Boolean_Type_String_TypeNameStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr, 100663473);
		}

		// Token: 0x060001AA RID: 426 RVA: 0x00002BBC File Offset: 0x00000DBC
		public TypeExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400010A RID: 266
		private static readonly IntPtr NativeMethodInfoPtr_IsAssignableToTypeName_Public_Static_Boolean_CachedType_String_TypeNameStyle_0;

		// Token: 0x0400010B RID: 267
		private static readonly IntPtr NativeMethodInfoPtr_IsAssignableToTypeName_Public_Static_Boolean_Type_String_TypeNameStyle_0;

		// Token: 0x0400010C RID: 268
		private static readonly IntPtr NativeMethodInfoPtr_InheritsFromTypeName_Public_Static_Boolean_Type_String_TypeNameStyle_0;
	}
}

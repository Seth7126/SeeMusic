using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace Parse.Utilities
{
	// Token: 0x020000B1 RID: 177
	public static class Conversion : Object
	{
		// Token: 0x06000661 RID: 1633 RVA: 0x000235DC File Offset: 0x000217DC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1018691, RefRangeEnd = 1018699, XrefRangeStart = 1018685, XrefRangeEnd = 1018691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T As<T>(Object value) where T : class
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Conversion.MethodInfoStoreGeneric_As_Public_Static_T_Object_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x00023634 File Offset: 0x00021834
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1018699, XrefRangeEnd = 1018704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T To<T>(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Conversion.MethodInfoStoreGeneric_To_Public_Static_T_Object_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x0002368C File Offset: 0x0002188C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1018704, XrefRangeEnd = 1018823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object ConvertTo<T>(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Conversion.MethodInfoStoreGeneric_ConvertTo_Internal_Static_Object_Object_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x000236EC File Offset: 0x000218EC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1018861, RefRangeEnd = 1018863, XrefRangeStart = 1018823, XrefRangeEnd = 1018861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetInterfaceType(Type objType, Type genericInterfaceType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(genericInterfaceType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Conversion.NativeMethodInfoPtr_GetInterfaceType_Private_Static_Type_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x00023764 File Offset: 0x00021964
		// Note: this type is marked as 'beforefieldinit'.
		static Conversion()
		{
			Il2CppClassPointerStore<Conversion>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Utilities", "Conversion");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Conversion>.NativeClassPtr);
			Conversion.NativeFieldInfoPtr_interfaceLookupCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Conversion>.NativeClassPtr, "interfaceLookupCache");
			Conversion.NativeMethodInfoPtr_As_Public_Static_T_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Conversion>.NativeClassPtr, 100664096);
			Conversion.NativeMethodInfoPtr_To_Public_Static_T_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Conversion>.NativeClassPtr, 100664097);
			Conversion.NativeMethodInfoPtr_ConvertTo_Internal_Static_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Conversion>.NativeClassPtr, 100664098);
			Conversion.NativeMethodInfoPtr_GetInterfaceType_Private_Static_Type_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Conversion>.NativeClassPtr, 100664099);
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x00002409 File Offset: 0x00000609
		public Conversion(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000667 RID: 1639 RVA: 0x000237F8 File Offset: 0x000219F8
		// (set) Token: 0x06000668 RID: 1640 RVA: 0x00023823 File Offset: 0x00021A23
		public unsafe static Dictionary<Tuple<Type, Type>, Type> interfaceLookupCache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Conversion.NativeFieldInfoPtr_interfaceLookupCache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Tuple<Type, Type>, Type>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Conversion.NativeFieldInfoPtr_interfaceLookupCache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000496 RID: 1174
		private static readonly IntPtr NativeFieldInfoPtr_interfaceLookupCache;

		// Token: 0x04000497 RID: 1175
		private static readonly IntPtr NativeMethodInfoPtr_As_Public_Static_T_Object_0;

		// Token: 0x04000498 RID: 1176
		private static readonly IntPtr NativeMethodInfoPtr_To_Public_Static_T_Object_0;

		// Token: 0x04000499 RID: 1177
		private static readonly IntPtr NativeMethodInfoPtr_ConvertTo_Internal_Static_Object_Object_0;

		// Token: 0x0400049A RID: 1178
		private static readonly IntPtr NativeMethodInfoPtr_GetInterfaceType_Private_Static_Type_Type_Type_0;

		// Token: 0x020000B2 RID: 178
		private sealed class MethodInfoStoreGeneric_As_Public_Static_T_Object_0<T>
		{
			// Token: 0x0400049B RID: 1179
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Conversion.NativeMethodInfoPtr_As_Public_Static_T_Object_0, Il2CppClassPointerStore<Conversion>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000B3 RID: 179
		private sealed class MethodInfoStoreGeneric_To_Public_Static_T_Object_0<T>
		{
			// Token: 0x0400049C RID: 1180
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Conversion.NativeMethodInfoPtr_To_Public_Static_T_Object_0, Il2CppClassPointerStore<Conversion>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000B4 RID: 180
		private sealed class MethodInfoStoreGeneric_ConvertTo_Internal_Static_Object_Object_0<T>
		{
			// Token: 0x0400049D RID: 1181
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Conversion.NativeMethodInfoPtr_ConvertTo_Internal_Static_Object_Object_0, Il2CppClassPointerStore<Conversion>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}

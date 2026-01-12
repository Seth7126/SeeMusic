using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace Crosstales.Common.Util
{
	// Token: 0x02000093 RID: 147
	public class XmlHelper : Object
	{
		// Token: 0x06000A57 RID: 2647 RVA: 0x00030CA0 File Offset: 0x0002EEA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1039796, XrefRangeEnd = 1039806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SerializeToFile<T>(T obj, string filename)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = obj;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref obj;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(filename);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(XmlHelper.MethodInfoStoreGeneric_SerializeToFile_Public_Static_Void_T_String_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x06000A58 RID: 2648 RVA: 0x00030D40 File Offset: 0x0002EF40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1039806, XrefRangeEnd = 1039813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string SerializeToString<T>(T obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = obj;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref obj;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(XmlHelper.MethodInfoStoreGeneric_SerializeToString_Public_Static_String_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return IL2CPP.Il2CppStringToManaged(intPtr2);
			}
		}

		// Token: 0x06000A59 RID: 2649 RVA: 0x00030DD4 File Offset: 0x0002EFD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1039813, XrefRangeEnd = 1039830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> SerializeToByteArray<T>(T obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = obj;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref obj;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(XmlHelper.MethodInfoStoreGeneric_SerializeToByteArray_Public_Static_Il2CppStructArray_1_Byte_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr2;
				return (intPtr4 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr4) : null;
			}
		}

		// Token: 0x06000A5A RID: 2650 RVA: 0x00030E70 File Offset: 0x0002F070
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1039830, XrefRangeEnd = 1039847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T DeserializeFromFile<T>(string filename, bool skipBOM = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(filename);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref skipBOM;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlHelper.MethodInfoStoreGeneric_DeserializeFromFile_Public_Static_T_String_Boolean_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06000A5B RID: 2651 RVA: 0x00030ED8 File Offset: 0x0002F0D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1039847, XrefRangeEnd = 1039867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T DeserializeFromString<T>(string xmlAsString, bool skipBOM = true)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(xmlAsString);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref skipBOM;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlHelper.MethodInfoStoreGeneric_DeserializeFromString_Public_Static_T_String_Boolean_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06000A5C RID: 2652 RVA: 0x00030F40 File Offset: 0x0002F140
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1039867, XrefRangeEnd = 1039883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T DeserializeFromByteArray<T>(Il2CppStructArray<byte> data)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlHelper.MethodInfoStoreGeneric_DeserializeFromByteArray_Public_Static_T_Il2CppStructArray_1_Byte_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x06000A5D RID: 2653 RVA: 0x00030F98 File Offset: 0x0002F198
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1039883, XrefRangeEnd = 1039894, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T DeserializeFromResource<T>(string resourceName, bool skipBOM = true)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(resourceName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref skipBOM;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlHelper.MethodInfoStoreGeneric_DeserializeFromResource_Public_Static_T_String_Boolean_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06000A5E RID: 2654 RVA: 0x00031000 File Offset: 0x0002F200
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlHelper()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlHelper>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlHelper.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A5F RID: 2655 RVA: 0x0003104C File Offset: 0x0002F24C
		// Note: this type is marked as 'beforefieldinit'.
		static XmlHelper()
		{
			Il2CppClassPointerStore<XmlHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Crosstales.Common.Util", "XmlHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlHelper>.NativeClassPtr);
			XmlHelper.NativeMethodInfoPtr_SerializeToFile_Public_Static_Void_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlHelper>.NativeClassPtr, 100664402);
			XmlHelper.NativeMethodInfoPtr_SerializeToString_Public_Static_String_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlHelper>.NativeClassPtr, 100664403);
			XmlHelper.NativeMethodInfoPtr_SerializeToByteArray_Public_Static_Il2CppStructArray_1_Byte_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlHelper>.NativeClassPtr, 100664404);
			XmlHelper.NativeMethodInfoPtr_DeserializeFromFile_Public_Static_T_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlHelper>.NativeClassPtr, 100664405);
			XmlHelper.NativeMethodInfoPtr_DeserializeFromString_Public_Static_T_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlHelper>.NativeClassPtr, 100664406);
			XmlHelper.NativeMethodInfoPtr_DeserializeFromByteArray_Public_Static_T_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlHelper>.NativeClassPtr, 100664407);
			XmlHelper.NativeMethodInfoPtr_DeserializeFromResource_Public_Static_T_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlHelper>.NativeClassPtr, 100664408);
			XmlHelper.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlHelper>.NativeClassPtr, 100664409);
		}

		// Token: 0x06000A60 RID: 2656 RVA: 0x000027A0 File Offset: 0x000009A0
		public XmlHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000749 RID: 1865
		private static readonly IntPtr NativeMethodInfoPtr_SerializeToFile_Public_Static_Void_T_String_0;

		// Token: 0x0400074A RID: 1866
		private static readonly IntPtr NativeMethodInfoPtr_SerializeToString_Public_Static_String_T_0;

		// Token: 0x0400074B RID: 1867
		private static readonly IntPtr NativeMethodInfoPtr_SerializeToByteArray_Public_Static_Il2CppStructArray_1_Byte_T_0;

		// Token: 0x0400074C RID: 1868
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeFromFile_Public_Static_T_String_Boolean_0;

		// Token: 0x0400074D RID: 1869
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeFromString_Public_Static_T_String_Boolean_0;

		// Token: 0x0400074E RID: 1870
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeFromByteArray_Public_Static_T_Il2CppStructArray_1_Byte_0;

		// Token: 0x0400074F RID: 1871
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeFromResource_Public_Static_T_String_Boolean_0;

		// Token: 0x04000750 RID: 1872
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x02000094 RID: 148
		private sealed class MethodInfoStoreGeneric_SerializeToFile_Public_Static_Void_T_String_0<T>
		{
			// Token: 0x04000751 RID: 1873
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(XmlHelper.NativeMethodInfoPtr_SerializeToFile_Public_Static_Void_T_String_0, Il2CppClassPointerStore<XmlHelper>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000095 RID: 149
		private sealed class MethodInfoStoreGeneric_SerializeToString_Public_Static_String_T_0<T>
		{
			// Token: 0x04000752 RID: 1874
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(XmlHelper.NativeMethodInfoPtr_SerializeToString_Public_Static_String_T_0, Il2CppClassPointerStore<XmlHelper>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000096 RID: 150
		private sealed class MethodInfoStoreGeneric_SerializeToByteArray_Public_Static_Il2CppStructArray_1_Byte_T_0<T>
		{
			// Token: 0x04000753 RID: 1875
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(XmlHelper.NativeMethodInfoPtr_SerializeToByteArray_Public_Static_Il2CppStructArray_1_Byte_T_0, Il2CppClassPointerStore<XmlHelper>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000097 RID: 151
		private sealed class MethodInfoStoreGeneric_DeserializeFromFile_Public_Static_T_String_Boolean_0<T>
		{
			// Token: 0x04000754 RID: 1876
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(XmlHelper.NativeMethodInfoPtr_DeserializeFromFile_Public_Static_T_String_Boolean_0, Il2CppClassPointerStore<XmlHelper>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000098 RID: 152
		private sealed class MethodInfoStoreGeneric_DeserializeFromString_Public_Static_T_String_Boolean_0<T>
		{
			// Token: 0x04000755 RID: 1877
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(XmlHelper.NativeMethodInfoPtr_DeserializeFromString_Public_Static_T_String_Boolean_0, Il2CppClassPointerStore<XmlHelper>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000099 RID: 153
		private sealed class MethodInfoStoreGeneric_DeserializeFromByteArray_Public_Static_T_Il2CppStructArray_1_Byte_0<T>
		{
			// Token: 0x04000756 RID: 1878
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(XmlHelper.NativeMethodInfoPtr_DeserializeFromByteArray_Public_Static_T_Il2CppStructArray_1_Byte_0, Il2CppClassPointerStore<XmlHelper>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200009A RID: 154
		private sealed class MethodInfoStoreGeneric_DeserializeFromResource_Public_Static_T_String_Boolean_0<T>
		{
			// Token: 0x04000757 RID: 1879
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(XmlHelper.NativeMethodInfoPtr_DeserializeFromResource_Public_Static_T_String_Boolean_0, Il2CppClassPointerStore<XmlHelper>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}

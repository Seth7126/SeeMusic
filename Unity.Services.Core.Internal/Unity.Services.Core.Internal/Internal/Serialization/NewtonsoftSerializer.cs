using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;
using Newtonsoft.Json;

namespace Unity.Services.Core.Internal.Serialization
{
	// Token: 0x02000057 RID: 87
	public class NewtonsoftSerializer : Object
	{
		// Token: 0x06000203 RID: 515 RVA: 0x0000AFAC File Offset: 0x000091AC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1161172, RefRangeEnd = 1161176, XrefRangeStart = 1161169, XrefRangeEnd = 1161172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NewtonsoftSerializer(JsonSerializerSettings settings = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NewtonsoftSerializer>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(settings);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NewtonsoftSerializer.NativeMethodInfoPtr__ctor_Public_Void_JsonSerializerSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000204 RID: 516 RVA: 0x0000B010 File Offset: 0x00009210
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NewtonsoftSerializer(JsonSerializer serializer)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NewtonsoftSerializer>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serializer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NewtonsoftSerializer.NativeMethodInfoPtr__ctor_Internal_Void_JsonSerializer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000205 RID: 517 RVA: 0x0000B074 File Offset: 0x00009274
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161176, XrefRangeEnd = 1161210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string SerializeObject<T>(T value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = value;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref value;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(NewtonsoftSerializer.MethodInfoStoreGeneric_SerializeObject_Public_Virtual_Final_New_String_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return IL2CPP.Il2CppStringToManaged(intPtr2);
			}
		}

		// Token: 0x06000206 RID: 518 RVA: 0x0000B114 File Offset: 0x00009314
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161210, XrefRangeEnd = 1161231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual T DeserializeObject<T>(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NewtonsoftSerializer.MethodInfoStoreGeneric_DeserializeObject_Public_Virtual_Final_New_T_String_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x06000207 RID: 519 RVA: 0x0000B178 File Offset: 0x00009378
		// Note: this type is marked as 'beforefieldinit'.
		static NewtonsoftSerializer()
		{
			Il2CppClassPointerStore<NewtonsoftSerializer>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Internal.dll", "Unity.Services.Core.Internal.Serialization", "NewtonsoftSerializer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NewtonsoftSerializer>.NativeClassPtr);
			NewtonsoftSerializer.NativeFieldInfoPtr_m_Serializer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NewtonsoftSerializer>.NativeClassPtr, "m_Serializer");
			NewtonsoftSerializer.NativeMethodInfoPtr__ctor_Public_Void_JsonSerializerSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NewtonsoftSerializer>.NativeClassPtr, 100663479);
			NewtonsoftSerializer.NativeMethodInfoPtr__ctor_Internal_Void_JsonSerializer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NewtonsoftSerializer>.NativeClassPtr, 100663480);
			NewtonsoftSerializer.NativeMethodInfoPtr_SerializeObject_Public_Virtual_Final_New_String_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NewtonsoftSerializer>.NativeClassPtr, 100663481);
			NewtonsoftSerializer.NativeMethodInfoPtr_DeserializeObject_Public_Virtual_Final_New_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NewtonsoftSerializer>.NativeClassPtr, 100663482);
		}

		// Token: 0x06000208 RID: 520 RVA: 0x00002E68 File Offset: 0x00001068
		public NewtonsoftSerializer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000209 RID: 521 RVA: 0x0000B20C File Offset: 0x0000940C
		// (set) Token: 0x0600020A RID: 522 RVA: 0x0000B240 File Offset: 0x00009440
		public unsafe JsonSerializer m_Serializer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NewtonsoftSerializer.NativeFieldInfoPtr_m_Serializer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonSerializer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NewtonsoftSerializer.NativeFieldInfoPtr_m_Serializer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000133 RID: 307
		private static readonly IntPtr NativeFieldInfoPtr_m_Serializer;

		// Token: 0x04000134 RID: 308
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_JsonSerializerSettings_0;

		// Token: 0x04000135 RID: 309
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_JsonSerializer_0;

		// Token: 0x04000136 RID: 310
		private static readonly IntPtr NativeMethodInfoPtr_SerializeObject_Public_Virtual_Final_New_String_T_0;

		// Token: 0x04000137 RID: 311
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeObject_Public_Virtual_Final_New_T_String_0;

		// Token: 0x02000058 RID: 88
		private sealed class MethodInfoStoreGeneric_SerializeObject_Public_Virtual_Final_New_String_T_0<T>
		{
			// Token: 0x04000138 RID: 312
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(NewtonsoftSerializer.NativeMethodInfoPtr_SerializeObject_Public_Virtual_Final_New_String_T_0, Il2CppClassPointerStore<NewtonsoftSerializer>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000059 RID: 89
		private sealed class MethodInfoStoreGeneric_DeserializeObject_Public_Virtual_Final_New_T_String_0<T>
		{
			// Token: 0x04000139 RID: 313
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(NewtonsoftSerializer.NativeMethodInfoPtr_DeserializeObject_Public_Virtual_Final_New_T_String_0, Il2CppClassPointerStore<NewtonsoftSerializer>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}

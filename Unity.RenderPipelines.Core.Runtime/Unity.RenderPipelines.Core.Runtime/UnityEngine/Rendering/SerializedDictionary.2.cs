using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering
{
	// Token: 0x020000C2 RID: 194
	[Serializable]
	public class SerializedDictionary<K, V, SK, SV> : Dictionary<K, V>
	{
		// Token: 0x06000924 RID: 2340 RVA: 0x0002C178 File Offset: 0x0002A378
		[CallerCount(0)]
		public unsafe virtual SK SerializeKey(K key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(K).IsValueType)
				{
					K k = key;
					intPtr = ((k is string) ? IL2CPP.ManagedStringToIl2Cpp(k as string) : IL2CPP.Il2CppObjectBaseToPtr(k as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref key;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SerializedDictionary<K, V, SK, SV>.NativeMethodInfoPtr_SerializeKey_Public_Abstract_Virtual_New_SK_K_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return IL2CPP.PointerToValueGeneric<SK>(intPtr2, false, true);
			}
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x0002C228 File Offset: 0x0002A428
		[CallerCount(0)]
		public unsafe virtual SV SerializeValue(V value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(V).IsValueType)
				{
					V v = value;
					intPtr = ((v is string) ? IL2CPP.ManagedStringToIl2Cpp(v as string) : IL2CPP.Il2CppObjectBaseToPtr(v as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref value;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SerializedDictionary<K, V, SK, SV>.NativeMethodInfoPtr_SerializeValue_Public_Abstract_Virtual_New_SV_V_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return IL2CPP.PointerToValueGeneric<SV>(intPtr2, false, true);
			}
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x0002C2D8 File Offset: 0x0002A4D8
		[CallerCount(0)]
		public unsafe virtual K DeserializeKey(SK serializedKey)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(SK).IsValueType)
				{
					SK sk = serializedKey;
					intPtr = ((sk is string) ? IL2CPP.ManagedStringToIl2Cpp(sk as string) : IL2CPP.Il2CppObjectBaseToPtr(sk as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref serializedKey;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SerializedDictionary<K, V, SK, SV>.NativeMethodInfoPtr_DeserializeKey_Public_Abstract_Virtual_New_K_SK_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return IL2CPP.PointerToValueGeneric<K>(intPtr2, false, true);
			}
		}

		// Token: 0x06000927 RID: 2343 RVA: 0x0002C388 File Offset: 0x0002A588
		[CallerCount(0)]
		public unsafe virtual V DeserializeValue(SV serializedValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(SV).IsValueType)
				{
					SV sv = serializedValue;
					intPtr = ((sv is string) ? IL2CPP.ManagedStringToIl2Cpp(sv as string) : IL2CPP.Il2CppObjectBaseToPtr(sv as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref serializedValue;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SerializedDictionary<K, V, SK, SV>.NativeMethodInfoPtr_DeserializeValue_Public_Abstract_Virtual_New_V_SV_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return IL2CPP.PointerToValueGeneric<V>(intPtr2, false, true);
			}
		}

		// Token: 0x06000928 RID: 2344 RVA: 0x0002C438 File Offset: 0x0002A638
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 929137, XrefRangeEnd = 929142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnBeforeSerialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializedDictionary<K, V, SK, SV>.NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x0002C47C File Offset: 0x0002A67C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 929142, XrefRangeEnd = 929144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnAfterDeserialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializedDictionary<K, V, SK, SV>.NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x0002C4C0 File Offset: 0x0002A6C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 929144, XrefRangeEnd = 929151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SerializedDictionary()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SerializedDictionary<K, V, SK, SV>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializedDictionary<K, V, SK, SV>.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x0002C50C File Offset: 0x0002A70C
		// Note: this type is marked as 'beforefieldinit'.
		static SerializedDictionary()
		{
			Il2CppClassPointerStore<SerializedDictionary<K, V, SK, SV>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "SerializedDictionary`4"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<K>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<V>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<SK>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<SV>.NativeClassPtr))
			})).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SerializedDictionary<K, V, SK, SV>>.NativeClassPtr);
			SerializedDictionary<K, V, SK, SV>.NativeFieldInfoPtr_m_Keys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializedDictionary<K, V, SK, SV>>.NativeClassPtr, "m_Keys");
			SerializedDictionary<K, V, SK, SV>.NativeFieldInfoPtr_m_Values = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializedDictionary<K, V, SK, SV>>.NativeClassPtr, "m_Values");
			SerializedDictionary<K, V, SK, SV>.NativeMethodInfoPtr_SerializeKey_Public_Abstract_Virtual_New_SK_K_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializedDictionary<K, V, SK, SV>>.NativeClassPtr, 100664205);
			SerializedDictionary<K, V, SK, SV>.NativeMethodInfoPtr_SerializeValue_Public_Abstract_Virtual_New_SV_V_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializedDictionary<K, V, SK, SV>>.NativeClassPtr, 100664206);
			SerializedDictionary<K, V, SK, SV>.NativeMethodInfoPtr_DeserializeKey_Public_Abstract_Virtual_New_K_SK_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializedDictionary<K, V, SK, SV>>.NativeClassPtr, 100664207);
			SerializedDictionary<K, V, SK, SV>.NativeMethodInfoPtr_DeserializeValue_Public_Abstract_Virtual_New_V_SV_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializedDictionary<K, V, SK, SV>>.NativeClassPtr, 100664208);
			SerializedDictionary<K, V, SK, SV>.NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializedDictionary<K, V, SK, SV>>.NativeClassPtr, 100664209);
			SerializedDictionary<K, V, SK, SV>.NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializedDictionary<K, V, SK, SV>>.NativeClassPtr, 100664210);
			SerializedDictionary<K, V, SK, SV>.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializedDictionary<K, V, SK, SV>>.NativeClassPtr, 100664211);
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x0002C661 File Offset: 0x0002A861
		public SerializedDictionary(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x0600092D RID: 2349 RVA: 0x0002C66C File Offset: 0x0002A86C
		// (set) Token: 0x0600092E RID: 2350 RVA: 0x0002C6A0 File Offset: 0x0002A8A0
		public unsafe List<SK> m_Keys
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializedDictionary<K, V, SK, SV>.NativeFieldInfoPtr_m_Keys);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<SK>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializedDictionary<K, V, SK, SV>.NativeFieldInfoPtr_m_Keys), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x0600092F RID: 2351 RVA: 0x0002C6C8 File Offset: 0x0002A8C8
		// (set) Token: 0x06000930 RID: 2352 RVA: 0x0002C6FC File Offset: 0x0002A8FC
		public unsafe List<SV> m_Values
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializedDictionary<K, V, SK, SV>.NativeFieldInfoPtr_m_Values);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<SV>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializedDictionary<K, V, SK, SV>.NativeFieldInfoPtr_m_Values), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400069F RID: 1695
		private static readonly IntPtr NativeFieldInfoPtr_m_Keys;

		// Token: 0x040006A0 RID: 1696
		private static readonly IntPtr NativeFieldInfoPtr_m_Values;

		// Token: 0x040006A1 RID: 1697
		private static readonly IntPtr NativeMethodInfoPtr_SerializeKey_Public_Abstract_Virtual_New_SK_K_0;

		// Token: 0x040006A2 RID: 1698
		private static readonly IntPtr NativeMethodInfoPtr_SerializeValue_Public_Abstract_Virtual_New_SV_V_0;

		// Token: 0x040006A3 RID: 1699
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeKey_Public_Abstract_Virtual_New_K_SK_0;

		// Token: 0x040006A4 RID: 1700
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeValue_Public_Abstract_Virtual_New_V_SV_0;

		// Token: 0x040006A5 RID: 1701
		private static readonly IntPtr NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0;

		// Token: 0x040006A6 RID: 1702
		private static readonly IntPtr NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0;

		// Token: 0x040006A7 RID: 1703
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}

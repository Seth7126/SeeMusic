using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x020000C1 RID: 193
	[Serializable]
	public class SerializedDictionary<K, V> : SerializedDictionary<K, V, K, V>
	{
		// Token: 0x0600091D RID: 2333 RVA: 0x0002BD80 File Offset: 0x00029F80
		[CallerCount(0)]
		public unsafe override K SerializeKey(K key)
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
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SerializedDictionary<K, V>.NativeMethodInfoPtr_SerializeKey_Public_Virtual_K_K_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return IL2CPP.PointerToValueGeneric<K>(intPtr2, false, true);
			}
		}

		// Token: 0x0600091E RID: 2334 RVA: 0x0002BE30 File Offset: 0x0002A030
		[CallerCount(0)]
		public unsafe override V SerializeValue(V val)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(V).IsValueType)
				{
					V v = val;
					intPtr = ((v is string) ? IL2CPP.ManagedStringToIl2Cpp(v as string) : IL2CPP.Il2CppObjectBaseToPtr(v as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref val;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SerializedDictionary<K, V>.NativeMethodInfoPtr_SerializeValue_Public_Virtual_V_V_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return IL2CPP.PointerToValueGeneric<V>(intPtr2, false, true);
			}
		}

		// Token: 0x0600091F RID: 2335 RVA: 0x0002BEE0 File Offset: 0x0002A0E0
		[CallerCount(0)]
		public unsafe override K DeserializeKey(K key)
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
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SerializedDictionary<K, V>.NativeMethodInfoPtr_DeserializeKey_Public_Virtual_K_K_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return IL2CPP.PointerToValueGeneric<K>(intPtr2, false, true);
			}
		}

		// Token: 0x06000920 RID: 2336 RVA: 0x0002BF90 File Offset: 0x0002A190
		[CallerCount(0)]
		public unsafe override V DeserializeValue(V val)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(V).IsValueType)
				{
					V v = val;
					intPtr = ((v is string) ? IL2CPP.ManagedStringToIl2Cpp(v as string) : IL2CPP.Il2CppObjectBaseToPtr(v as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref val;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SerializedDictionary<K, V>.NativeMethodInfoPtr_DeserializeValue_Public_Virtual_V_V_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return IL2CPP.PointerToValueGeneric<V>(intPtr2, false, true);
			}
		}

		// Token: 0x06000921 RID: 2337 RVA: 0x0002C040 File Offset: 0x0002A240
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 615500, RefRangeEnd = 615507, XrefRangeStart = 615500, XrefRangeEnd = 615507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SerializedDictionary()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SerializedDictionary<K, V>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializedDictionary<K, V>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000922 RID: 2338 RVA: 0x0002C08C File Offset: 0x0002A28C
		// Note: this type is marked as 'beforefieldinit'.
		static SerializedDictionary()
		{
			Il2CppClassPointerStore<SerializedDictionary<K, V>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "SerializedDictionary`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<K>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<V>.NativeClassPtr))
			})).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SerializedDictionary<K, V>>.NativeClassPtr);
			SerializedDictionary<K, V>.NativeMethodInfoPtr_SerializeKey_Public_Virtual_K_K_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializedDictionary<K, V>>.NativeClassPtr, 100664200);
			SerializedDictionary<K, V>.NativeMethodInfoPtr_SerializeValue_Public_Virtual_V_V_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializedDictionary<K, V>>.NativeClassPtr, 100664201);
			SerializedDictionary<K, V>.NativeMethodInfoPtr_DeserializeKey_Public_Virtual_K_K_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializedDictionary<K, V>>.NativeClassPtr, 100664202);
			SerializedDictionary<K, V>.NativeMethodInfoPtr_DeserializeValue_Public_Virtual_V_V_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializedDictionary<K, V>>.NativeClassPtr, 100664203);
			SerializedDictionary<K, V>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializedDictionary<K, V>>.NativeClassPtr, 100664204);
		}

		// Token: 0x06000923 RID: 2339 RVA: 0x0002C16D File Offset: 0x0002A36D
		public SerializedDictionary(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400069A RID: 1690
		private static readonly IntPtr NativeMethodInfoPtr_SerializeKey_Public_Virtual_K_K_0;

		// Token: 0x0400069B RID: 1691
		private static readonly IntPtr NativeMethodInfoPtr_SerializeValue_Public_Virtual_V_V_0;

		// Token: 0x0400069C RID: 1692
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeKey_Public_Virtual_K_K_0;

		// Token: 0x0400069D RID: 1693
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeValue_Public_Virtual_V_V_0;

		// Token: 0x0400069E RID: 1694
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}

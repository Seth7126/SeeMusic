using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Collections
{
	// Token: 0x020006BD RID: 1725
	public static class HashHelpers : Object
	{
		// Token: 0x0600538C RID: 21388 RVA: 0x001C29E4 File Offset: 0x001C0BE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1356390, XrefRangeEnd = 1356391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsPrime(int candidate)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref candidate;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HashHelpers.NativeMethodInfoPtr_IsPrime_Public_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600538D RID: 21389 RVA: 0x001C2A38 File Offset: 0x001C0C38
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1356406, RefRangeEnd = 1356414, XrefRangeStart = 1356391, XrefRangeEnd = 1356406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetPrime(int min)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref min;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HashHelpers.NativeMethodInfoPtr_GetPrime_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600538E RID: 21390 RVA: 0x001C2A8C File Offset: 0x001C0C8C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1356415, RefRangeEnd = 1356421, XrefRangeStart = 1356414, XrefRangeEnd = 1356415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ExpandPrime(int oldSize)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref oldSize;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HashHelpers.NativeMethodInfoPtr_ExpandPrime_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170014F6 RID: 5366
		// (get) Token: 0x0600538F RID: 21391 RVA: 0x001C2AE0 File Offset: 0x001C0CE0
		public unsafe static ConditionalWeakTable<Object, SerializationInfo> SerializationInfoTable
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1356437, RefRangeEnd = 1356440, XrefRangeStart = 1356421, XrefRangeEnd = 1356437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HashHelpers.NativeMethodInfoPtr_get_SerializationInfoTable_Internal_Static_get_ConditionalWeakTable_2_Object_SerializationInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ConditionalWeakTable<Object, SerializationInfo>>(intPtr3) : null;
			}
		}

		// Token: 0x06005390 RID: 21392 RVA: 0x001C2B28 File Offset: 0x001C0D28
		// Note: this type is marked as 'beforefieldinit'.
		static HashHelpers()
		{
			Il2CppClassPointerStore<HashHelpers>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Collections", "HashHelpers");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HashHelpers>.NativeClassPtr);
			HashHelpers.NativeFieldInfoPtr_primes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HashHelpers>.NativeClassPtr, "primes");
			HashHelpers.NativeFieldInfoPtr_s_serializationInfoTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HashHelpers>.NativeClassPtr, "s_serializationInfoTable");
			HashHelpers.NativeMethodInfoPtr_IsPrime_Public_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HashHelpers>.NativeClassPtr, 100674391);
			HashHelpers.NativeMethodInfoPtr_GetPrime_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HashHelpers>.NativeClassPtr, 100674392);
			HashHelpers.NativeMethodInfoPtr_ExpandPrime_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HashHelpers>.NativeClassPtr, 100674393);
			HashHelpers.NativeMethodInfoPtr_get_SerializationInfoTable_Internal_Static_get_ConditionalWeakTable_2_Object_SerializationInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HashHelpers>.NativeClassPtr, 100674394);
		}

		// Token: 0x06005391 RID: 21393 RVA: 0x0000215C File Offset: 0x0000035C
		public HashHelpers(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170014F4 RID: 5364
		// (get) Token: 0x06005392 RID: 21394 RVA: 0x001C2BD0 File Offset: 0x001C0DD0
		// (set) Token: 0x06005393 RID: 21395 RVA: 0x001C2BFB File Offset: 0x001C0DFB
		public unsafe static Il2CppStructArray<int> primes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(HashHelpers.NativeFieldInfoPtr_primes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HashHelpers.NativeFieldInfoPtr_primes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170014F5 RID: 5365
		// (get) Token: 0x06005394 RID: 21396 RVA: 0x001C2C10 File Offset: 0x001C0E10
		// (set) Token: 0x06005395 RID: 21397 RVA: 0x001C2C3B File Offset: 0x001C0E3B
		public unsafe static ConditionalWeakTable<Object, SerializationInfo> s_serializationInfoTable
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(HashHelpers.NativeFieldInfoPtr_s_serializationInfoTable, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConditionalWeakTable<Object, SerializationInfo>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HashHelpers.NativeFieldInfoPtr_s_serializationInfoTable, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040046BB RID: 18107
		private static readonly IntPtr NativeFieldInfoPtr_primes;

		// Token: 0x040046BC RID: 18108
		private static readonly IntPtr NativeFieldInfoPtr_s_serializationInfoTable;

		// Token: 0x040046BD RID: 18109
		private static readonly IntPtr NativeMethodInfoPtr_IsPrime_Public_Static_Boolean_Int32_0;

		// Token: 0x040046BE RID: 18110
		private static readonly IntPtr NativeMethodInfoPtr_GetPrime_Public_Static_Int32_Int32_0;

		// Token: 0x040046BF RID: 18111
		private static readonly IntPtr NativeMethodInfoPtr_ExpandPrime_Public_Static_Int32_Int32_0;

		// Token: 0x040046C0 RID: 18112
		private static readonly IntPtr NativeMethodInfoPtr_get_SerializationInfoTable_Internal_Static_get_ConditionalWeakTable_2_Object_SerializationInfo_0;
	}
}

using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x020003D4 RID: 980
	public class CryptoConfig : Object
	{
		// Token: 0x06002FA5 RID: 12197 RVA: 0x0010CE84 File Offset: 0x0010B084
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1314694, RefRangeEnd = 1314695, XrefRangeStart = 1314690, XrefRangeEnd = 1314694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object CreateFromName(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CryptoConfig.NativeMethodInfoPtr_CreateFromName_Public_Static_Object_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06002FA6 RID: 12198 RVA: 0x0010CEE4 File Offset: 0x0010B0E4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1315000, RefRangeEnd = 1315002, XrefRangeStart = 1314695, XrefRangeEnd = 1315000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object CreateFromName(string name, Il2CppReferenceArray<Object> args = null)
		{
			if (args == null)
			{
				args = new Il2CppReferenceArray<Object>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CryptoConfig.NativeMethodInfoPtr_CreateFromName_Public_Static_Object_String_Il2CppReferenceArray_1_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06002FA7 RID: 12199 RVA: 0x0010CF70 File Offset: 0x0010B170
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1315050, RefRangeEnd = 1315057, XrefRangeStart = 1315002, XrefRangeEnd = 1315050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string MapNameToOID(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CryptoConfig.NativeMethodInfoPtr_MapNameToOID_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002FA8 RID: 12200 RVA: 0x0010CFC4 File Offset: 0x0010B1C4
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1315089, RefRangeEnd = 1315101, XrefRangeStart = 1315057, XrefRangeEnd = 1315089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> EncodeOID(string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CryptoConfig.NativeMethodInfoPtr_EncodeOID_Public_Static_Il2CppStructArray_1_Byte_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06002FA9 RID: 12201 RVA: 0x0010D024 File Offset: 0x0010B224
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1315108, RefRangeEnd = 1315109, XrefRangeStart = 1315101, XrefRangeEnd = 1315108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> EncodeLongNumber(long x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CryptoConfig.NativeMethodInfoPtr_EncodeLongNumber_Private_Static_Il2CppStructArray_1_Byte_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x17000A12 RID: 2578
		// (get) Token: 0x06002FAA RID: 12202 RVA: 0x0010D080 File Offset: 0x0010B280
		public unsafe static bool AllowOnlyFipsAlgorithms
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CryptoConfig.NativeMethodInfoPtr_get_AllowOnlyFipsAlgorithms_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FAB RID: 12203 RVA: 0x0010D0C1 File Offset: 0x0010B2C1
		public static Object CreateFromName(string name, params Object[] args)
		{
			return CryptoConfig.CreateFromName(name, new Il2CppReferenceArray<Object>(args));
		}

		// Token: 0x06002FAC RID: 12204 RVA: 0x0010D0D8 File Offset: 0x0010B2D8
		// Note: this type is marked as 'beforefieldinit'.
		static CryptoConfig()
		{
			Il2CppClassPointerStore<CryptoConfig>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "CryptoConfig");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CryptoConfig>.NativeClassPtr);
			CryptoConfig.NativeFieldInfoPtr_lockObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoConfig>.NativeClassPtr, "lockObject");
			CryptoConfig.NativeFieldInfoPtr_algorithms = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CryptoConfig>.NativeClassPtr, "algorithms");
			CryptoConfig.NativeMethodInfoPtr_CreateFromName_Public_Static_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoConfig>.NativeClassPtr, 100670031);
			CryptoConfig.NativeMethodInfoPtr_CreateFromName_Public_Static_Object_String_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoConfig>.NativeClassPtr, 100670032);
			CryptoConfig.NativeMethodInfoPtr_MapNameToOID_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoConfig>.NativeClassPtr, 100670033);
			CryptoConfig.NativeMethodInfoPtr_EncodeOID_Public_Static_Il2CppStructArray_1_Byte_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoConfig>.NativeClassPtr, 100670034);
			CryptoConfig.NativeMethodInfoPtr_EncodeLongNumber_Private_Static_Il2CppStructArray_1_Byte_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoConfig>.NativeClassPtr, 100670035);
			CryptoConfig.NativeMethodInfoPtr_get_AllowOnlyFipsAlgorithms_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoConfig>.NativeClassPtr, 100670036);
		}

		// Token: 0x06002FAD RID: 12205 RVA: 0x0000215C File Offset: 0x0000035C
		public CryptoConfig(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000A10 RID: 2576
		// (get) Token: 0x06002FAE RID: 12206 RVA: 0x0010D1A8 File Offset: 0x0010B3A8
		// (set) Token: 0x06002FAF RID: 12207 RVA: 0x0010D1D3 File Offset: 0x0010B3D3
		public unsafe static Object lockObject
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CryptoConfig.NativeFieldInfoPtr_lockObject, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CryptoConfig.NativeFieldInfoPtr_lockObject, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A11 RID: 2577
		// (get) Token: 0x06002FB0 RID: 12208 RVA: 0x0010D1E8 File Offset: 0x0010B3E8
		// (set) Token: 0x06002FB1 RID: 12209 RVA: 0x0010D213 File Offset: 0x0010B413
		public unsafe static Dictionary<string, Type> algorithms
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CryptoConfig.NativeFieldInfoPtr_algorithms, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Type>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CryptoConfig.NativeFieldInfoPtr_algorithms, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400299D RID: 10653
		private static readonly IntPtr NativeFieldInfoPtr_lockObject;

		// Token: 0x0400299E RID: 10654
		private static readonly IntPtr NativeFieldInfoPtr_algorithms;

		// Token: 0x0400299F RID: 10655
		private static readonly IntPtr NativeMethodInfoPtr_CreateFromName_Public_Static_Object_String_0;

		// Token: 0x040029A0 RID: 10656
		private static readonly IntPtr NativeMethodInfoPtr_CreateFromName_Public_Static_Object_String_Il2CppReferenceArray_1_Object_0;

		// Token: 0x040029A1 RID: 10657
		private static readonly IntPtr NativeMethodInfoPtr_MapNameToOID_Public_Static_String_String_0;

		// Token: 0x040029A2 RID: 10658
		private static readonly IntPtr NativeMethodInfoPtr_EncodeOID_Public_Static_Il2CppStructArray_1_Byte_String_0;

		// Token: 0x040029A3 RID: 10659
		private static readonly IntPtr NativeMethodInfoPtr_EncodeLongNumber_Private_Static_Il2CppStructArray_1_Byte_Int64_0;

		// Token: 0x040029A4 RID: 10660
		private static readonly IntPtr NativeMethodInfoPtr_get_AllowOnlyFipsAlgorithms_Public_Static_get_Boolean_0;
	}
}

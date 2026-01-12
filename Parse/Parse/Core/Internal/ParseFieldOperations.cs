using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Parse.Core.Internal
{
	// Token: 0x0200013F RID: 319
	public static class ParseFieldOperations : Object
	{
		// Token: 0x06000BD8 RID: 3032 RVA: 0x0003DE20 File Offset: 0x0003C020
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027024, XrefRangeEnd = 1027030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IParseFieldOperation Decode(IDictionary<string, Object> json)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(json);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseFieldOperations.NativeMethodInfoPtr_Decode_Public_Static_IParseFieldOperation_IDictionary_2_String_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseFieldOperation>(intPtr3) : null;
			}
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06000BD9 RID: 3033 RVA: 0x0003DE80 File Offset: 0x0003C080
		public unsafe static IEqualityComparer<Object> ParseObjectComparer
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1027040, RefRangeEnd = 1027041, XrefRangeStart = 1027030, XrefRangeEnd = 1027040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseFieldOperations.NativeMethodInfoPtr_get_ParseObjectComparer_Public_Static_get_IEqualityComparer_1_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEqualityComparer<Object>>(intPtr3) : null;
			}
		}

		// Token: 0x06000BDA RID: 3034 RVA: 0x0003DEC8 File Offset: 0x0003C0C8
		// Note: this type is marked as 'beforefieldinit'.
		static ParseFieldOperations()
		{
			Il2CppClassPointerStore<ParseFieldOperations>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "ParseFieldOperations");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseFieldOperations>.NativeClassPtr);
			ParseFieldOperations.NativeFieldInfoPtr_comparer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseFieldOperations>.NativeClassPtr, "comparer");
			ParseFieldOperations.NativeMethodInfoPtr_Decode_Public_Static_IParseFieldOperation_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseFieldOperations>.NativeClassPtr, 100664721);
			ParseFieldOperations.NativeMethodInfoPtr_get_ParseObjectComparer_Public_Static_get_IEqualityComparer_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseFieldOperations>.NativeClassPtr, 100664722);
		}

		// Token: 0x06000BDB RID: 3035 RVA: 0x00002409 File Offset: 0x00000609
		public ParseFieldOperations(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06000BDC RID: 3036 RVA: 0x0003DF34 File Offset: 0x0003C134
		// (set) Token: 0x06000BDD RID: 3037 RVA: 0x0003DF5F File Offset: 0x0003C15F
		public unsafe static ParseObjectIdComparer comparer
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParseFieldOperations.NativeFieldInfoPtr_comparer, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseObjectIdComparer>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseFieldOperations.NativeFieldInfoPtr_comparer, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040007FF RID: 2047
		private static readonly IntPtr NativeFieldInfoPtr_comparer;

		// Token: 0x04000800 RID: 2048
		private static readonly IntPtr NativeMethodInfoPtr_Decode_Public_Static_IParseFieldOperation_IDictionary_2_String_Object_0;

		// Token: 0x04000801 RID: 2049
		private static readonly IntPtr NativeMethodInfoPtr_get_ParseObjectComparer_Public_Static_get_IEqualityComparer_1_Object_0;
	}
}

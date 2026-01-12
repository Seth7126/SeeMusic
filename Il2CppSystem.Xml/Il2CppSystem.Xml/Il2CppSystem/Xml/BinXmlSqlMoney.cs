using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml
{
	// Token: 0x02000010 RID: 16
	[StructLayout(2)]
	public struct BinXmlSqlMoney
	{
		// Token: 0x06000078 RID: 120 RVA: 0x00003D44 File Offset: 0x00001F44
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 492476, RefRangeEnd = 492490, XrefRangeStart = 492476, XrefRangeEnd = 492476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BinXmlSqlMoney(int v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinXmlSqlMoney.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00003D8C File Offset: 0x00001F8C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 492490, RefRangeEnd = 492497, XrefRangeStart = 492490, XrefRangeEnd = 492490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BinXmlSqlMoney(long v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinXmlSqlMoney.NativeMethodInfoPtr__ctor_Public_Void_Int64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00003DD4 File Offset: 0x00001FD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 492497, XrefRangeEnd = 492498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Decimal ToDecimal()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinXmlSqlMoney.NativeMethodInfoPtr_ToDecimal_Public_Decimal_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00003E18 File Offset: 0x00002018
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 492509, RefRangeEnd = 492511, XrefRangeStart = 492498, XrefRangeEnd = 492509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinXmlSqlMoney.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00003E54 File Offset: 0x00002054
		// Note: this type is marked as 'beforefieldinit'.
		static BinXmlSqlMoney()
		{
			Il2CppClassPointerStore<BinXmlSqlMoney>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml", "BinXmlSqlMoney");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BinXmlSqlMoney>.NativeClassPtr);
			BinXmlSqlMoney.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinXmlSqlMoney>.NativeClassPtr, "data");
			BinXmlSqlMoney.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinXmlSqlMoney>.NativeClassPtr, 100663330);
			BinXmlSqlMoney.NativeMethodInfoPtr__ctor_Public_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinXmlSqlMoney>.NativeClassPtr, 100663331);
			BinXmlSqlMoney.NativeMethodInfoPtr_ToDecimal_Public_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinXmlSqlMoney>.NativeClassPtr, 100663332);
			BinXmlSqlMoney.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinXmlSqlMoney>.NativeClassPtr, 100663333);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00003EE8 File Offset: 0x000020E8
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<BinXmlSqlMoney>.NativeClassPtr, ref this));
		}

		// Token: 0x04000091 RID: 145
		private static readonly IntPtr NativeFieldInfoPtr_data;

		// Token: 0x04000092 RID: 146
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04000093 RID: 147
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int64_0;

		// Token: 0x04000094 RID: 148
		private static readonly IntPtr NativeMethodInfoPtr_ToDecimal_Public_Decimal_0;

		// Token: 0x04000095 RID: 149
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000096 RID: 150
		[FieldOffset(0)]
		public long data;
	}
}

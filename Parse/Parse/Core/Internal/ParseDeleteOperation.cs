using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Parse.Core.Internal
{
	// Token: 0x0200013D RID: 317
	public class ParseDeleteOperation : Object
	{
		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06000BC8 RID: 3016 RVA: 0x0003D960 File Offset: 0x0003BB60
		public unsafe static ParseDeleteOperation Instance
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1026990, XrefRangeEnd = 1026994, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseDeleteOperation.NativeMethodInfoPtr_get_Instance_Public_Static_get_ParseDeleteOperation_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseDeleteOperation>(intPtr3) : null;
			}
		}

		// Token: 0x06000BC9 RID: 3017 RVA: 0x0003D9A8 File Offset: 0x0003BBA8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseDeleteOperation()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseDeleteOperation>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseDeleteOperation.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BCA RID: 3018 RVA: 0x0003D9F4 File Offset: 0x0003BBF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1026994, XrefRangeEnd = 1027007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object Encode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseDeleteOperation.NativeMethodInfoPtr_Encode_Public_Virtual_Final_New_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000BCB RID: 3019 RVA: 0x0003DA4C File Offset: 0x0003BC4C
		[CallerCount(941)]
		[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IParseFieldOperation MergeWithPrevious(IParseFieldOperation previous)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(previous);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseDeleteOperation.NativeMethodInfoPtr_MergeWithPrevious_Public_Virtual_Final_New_IParseFieldOperation_IParseFieldOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseFieldOperation>(intPtr3) : null;
			}
		}

		// Token: 0x06000BCC RID: 3020 RVA: 0x0003DABC File Offset: 0x0003BCBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027007, XrefRangeEnd = 1027011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object Apply(Object oldValue, string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(oldValue);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseDeleteOperation.NativeMethodInfoPtr_Apply_Public_Virtual_Final_New_Object_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000BCD RID: 3021 RVA: 0x0003DB44 File Offset: 0x0003BD44
		// Note: this type is marked as 'beforefieldinit'.
		static ParseDeleteOperation()
		{
			Il2CppClassPointerStore<ParseDeleteOperation>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "ParseDeleteOperation");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseDeleteOperation>.NativeClassPtr);
			ParseDeleteOperation.NativeFieldInfoPtr_DeleteToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseDeleteOperation>.NativeClassPtr, "DeleteToken");
			ParseDeleteOperation.NativeFieldInfoPtr__Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseDeleteOperation>.NativeClassPtr, "_Instance");
			ParseDeleteOperation.NativeMethodInfoPtr_get_Instance_Public_Static_get_ParseDeleteOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseDeleteOperation>.NativeClassPtr, 100664712);
			ParseDeleteOperation.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseDeleteOperation>.NativeClassPtr, 100664713);
			ParseDeleteOperation.NativeMethodInfoPtr_Encode_Public_Virtual_Final_New_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseDeleteOperation>.NativeClassPtr, 100664714);
			ParseDeleteOperation.NativeMethodInfoPtr_MergeWithPrevious_Public_Virtual_Final_New_IParseFieldOperation_IParseFieldOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseDeleteOperation>.NativeClassPtr, 100664715);
			ParseDeleteOperation.NativeMethodInfoPtr_Apply_Public_Virtual_Final_New_Object_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseDeleteOperation>.NativeClassPtr, 100664716);
		}

		// Token: 0x06000BCE RID: 3022 RVA: 0x00002409 File Offset: 0x00000609
		public ParseDeleteOperation(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06000BCF RID: 3023 RVA: 0x0003DC00 File Offset: 0x0003BE00
		// (set) Token: 0x06000BD0 RID: 3024 RVA: 0x0003DC2B File Offset: 0x0003BE2B
		public unsafe static Object DeleteToken
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParseDeleteOperation.NativeFieldInfoPtr_DeleteToken, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseDeleteOperation.NativeFieldInfoPtr_DeleteToken, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000BD1 RID: 3025 RVA: 0x0003DC40 File Offset: 0x0003BE40
		// (set) Token: 0x06000BD2 RID: 3026 RVA: 0x0003DC6B File Offset: 0x0003BE6B
		public unsafe static ParseDeleteOperation _Instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParseDeleteOperation.NativeFieldInfoPtr__Instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseDeleteOperation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseDeleteOperation.NativeFieldInfoPtr__Instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040007F5 RID: 2037
		private static readonly IntPtr NativeFieldInfoPtr_DeleteToken;

		// Token: 0x040007F6 RID: 2038
		private static readonly IntPtr NativeFieldInfoPtr__Instance;

		// Token: 0x040007F7 RID: 2039
		private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Public_Static_get_ParseDeleteOperation_0;

		// Token: 0x040007F8 RID: 2040
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x040007F9 RID: 2041
		private static readonly IntPtr NativeMethodInfoPtr_Encode_Public_Virtual_Final_New_Object_0;

		// Token: 0x040007FA RID: 2042
		private static readonly IntPtr NativeMethodInfoPtr_MergeWithPrevious_Public_Virtual_Final_New_IParseFieldOperation_IParseFieldOperation_0;

		// Token: 0x040007FB RID: 2043
		private static readonly IntPtr NativeMethodInfoPtr_Apply_Public_Virtual_Final_New_Object_Object_String_0;
	}
}

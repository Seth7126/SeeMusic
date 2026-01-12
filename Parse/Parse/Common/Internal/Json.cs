using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Text.RegularExpressions;

namespace Parse.Common.Internal
{
	// Token: 0x020000F5 RID: 245
	public class Json : Object
	{
		// Token: 0x06000908 RID: 2312 RVA: 0x0003055C File Offset: 0x0002E75C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1021779, RefRangeEnd = 1021783, XrefRangeStart = 1021769, XrefRangeEnd = 1021779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object Parse(string input)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Json.NativeMethodInfoPtr_Parse_Public_Static_Object_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000909 RID: 2313 RVA: 0x000305BC File Offset: 0x0002E7BC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1021827, RefRangeEnd = 1021833, XrefRangeStart = 1021783, XrefRangeEnd = 1021827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Encode(IDictionary<string, Object> dict)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dict);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Json.NativeMethodInfoPtr_Encode_Public_Static_String_IDictionary_2_String_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x00030610 File Offset: 0x0002E810
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021833, XrefRangeEnd = 1021870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Encode(IList<Object> list)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Json.NativeMethodInfoPtr_Encode_Public_Static_String_IList_1_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x00030664 File Offset: 0x0002E864
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1021898, RefRangeEnd = 1021902, XrefRangeStart = 1021870, XrefRangeEnd = 1021898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Encode(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Json.NativeMethodInfoPtr_Encode_Public_Static_String_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600090C RID: 2316 RVA: 0x000306B8 File Offset: 0x0002E8B8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Json()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Json>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Json.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600090D RID: 2317 RVA: 0x00030704 File Offset: 0x0002E904
		// Note: this type is marked as 'beforefieldinit'.
		static Json()
		{
			Il2CppClassPointerStore<Json>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Common.Internal", "Json");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Json>.NativeClassPtr);
			Json.NativeFieldInfoPtr_startOfString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Json>.NativeClassPtr, "startOfString");
			Json.NativeFieldInfoPtr_startObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Json>.NativeClassPtr, "startObject");
			Json.NativeFieldInfoPtr_endObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Json>.NativeClassPtr, "endObject");
			Json.NativeFieldInfoPtr_startArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Json>.NativeClassPtr, "startArray");
			Json.NativeFieldInfoPtr_endArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Json>.NativeClassPtr, "endArray");
			Json.NativeFieldInfoPtr_valueSeparator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Json>.NativeClassPtr, "valueSeparator");
			Json.NativeFieldInfoPtr_nameSeparator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Json>.NativeClassPtr, "nameSeparator");
			Json.NativeFieldInfoPtr_falseValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Json>.NativeClassPtr, "falseValue");
			Json.NativeFieldInfoPtr_trueValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Json>.NativeClassPtr, "trueValue");
			Json.NativeFieldInfoPtr_nullValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Json>.NativeClassPtr, "nullValue");
			Json.NativeFieldInfoPtr_numberValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Json>.NativeClassPtr, "numberValue");
			Json.NativeFieldInfoPtr_stringValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Json>.NativeClassPtr, "stringValue");
			Json.NativeFieldInfoPtr_escapePattern = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Json>.NativeClassPtr, "escapePattern");
			Json.NativeMethodInfoPtr_Parse_Public_Static_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Json>.NativeClassPtr, 100664396);
			Json.NativeMethodInfoPtr_Encode_Public_Static_String_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Json>.NativeClassPtr, 100664397);
			Json.NativeMethodInfoPtr_Encode_Public_Static_String_IList_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Json>.NativeClassPtr, 100664398);
			Json.NativeMethodInfoPtr_Encode_Public_Static_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Json>.NativeClassPtr, 100664399);
			Json.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Json>.NativeClassPtr, 100664400);
		}

		// Token: 0x0600090E RID: 2318 RVA: 0x00002409 File Offset: 0x00000609
		public Json(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x0600090F RID: 2319 RVA: 0x0003089C File Offset: 0x0002EA9C
		// (set) Token: 0x06000910 RID: 2320 RVA: 0x000308BC File Offset: 0x0002EABC
		public unsafe static string startOfString
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Json.NativeFieldInfoPtr_startOfString, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Json.NativeFieldInfoPtr_startOfString, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000911 RID: 2321 RVA: 0x000308D4 File Offset: 0x0002EAD4
		// (set) Token: 0x06000912 RID: 2322 RVA: 0x000308F2 File Offset: 0x0002EAF2
		public unsafe static char startObject
		{
			get
			{
				char c;
				IL2CPP.il2cpp_field_static_get_value(Json.NativeFieldInfoPtr_startObject, (void*)(&c));
				return c;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Json.NativeFieldInfoPtr_startObject, (void*)(&value));
			}
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06000913 RID: 2323 RVA: 0x00030904 File Offset: 0x0002EB04
		// (set) Token: 0x06000914 RID: 2324 RVA: 0x00030922 File Offset: 0x0002EB22
		public unsafe static char endObject
		{
			get
			{
				char c;
				IL2CPP.il2cpp_field_static_get_value(Json.NativeFieldInfoPtr_endObject, (void*)(&c));
				return c;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Json.NativeFieldInfoPtr_endObject, (void*)(&value));
			}
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000915 RID: 2325 RVA: 0x00030934 File Offset: 0x0002EB34
		// (set) Token: 0x06000916 RID: 2326 RVA: 0x00030952 File Offset: 0x0002EB52
		public unsafe static char startArray
		{
			get
			{
				char c;
				IL2CPP.il2cpp_field_static_get_value(Json.NativeFieldInfoPtr_startArray, (void*)(&c));
				return c;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Json.NativeFieldInfoPtr_startArray, (void*)(&value));
			}
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000917 RID: 2327 RVA: 0x00030964 File Offset: 0x0002EB64
		// (set) Token: 0x06000918 RID: 2328 RVA: 0x00030982 File Offset: 0x0002EB82
		public unsafe static char endArray
		{
			get
			{
				char c;
				IL2CPP.il2cpp_field_static_get_value(Json.NativeFieldInfoPtr_endArray, (void*)(&c));
				return c;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Json.NativeFieldInfoPtr_endArray, (void*)(&value));
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000919 RID: 2329 RVA: 0x00030994 File Offset: 0x0002EB94
		// (set) Token: 0x0600091A RID: 2330 RVA: 0x000309B2 File Offset: 0x0002EBB2
		public unsafe static char valueSeparator
		{
			get
			{
				char c;
				IL2CPP.il2cpp_field_static_get_value(Json.NativeFieldInfoPtr_valueSeparator, (void*)(&c));
				return c;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Json.NativeFieldInfoPtr_valueSeparator, (void*)(&value));
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x0600091B RID: 2331 RVA: 0x000309C4 File Offset: 0x0002EBC4
		// (set) Token: 0x0600091C RID: 2332 RVA: 0x000309E2 File Offset: 0x0002EBE2
		public unsafe static char nameSeparator
		{
			get
			{
				char c;
				IL2CPP.il2cpp_field_static_get_value(Json.NativeFieldInfoPtr_nameSeparator, (void*)(&c));
				return c;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Json.NativeFieldInfoPtr_nameSeparator, (void*)(&value));
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x0600091D RID: 2333 RVA: 0x000309F4 File Offset: 0x0002EBF4
		// (set) Token: 0x0600091E RID: 2334 RVA: 0x00030A1F File Offset: 0x0002EC1F
		public unsafe static Il2CppStructArray<char> falseValue
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Json.NativeFieldInfoPtr_falseValue, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Json.NativeFieldInfoPtr_falseValue, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x0600091F RID: 2335 RVA: 0x00030A34 File Offset: 0x0002EC34
		// (set) Token: 0x06000920 RID: 2336 RVA: 0x00030A5F File Offset: 0x0002EC5F
		public unsafe static Il2CppStructArray<char> trueValue
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Json.NativeFieldInfoPtr_trueValue, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Json.NativeFieldInfoPtr_trueValue, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000921 RID: 2337 RVA: 0x00030A74 File Offset: 0x0002EC74
		// (set) Token: 0x06000922 RID: 2338 RVA: 0x00030A9F File Offset: 0x0002EC9F
		public unsafe static Il2CppStructArray<char> nullValue
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Json.NativeFieldInfoPtr_nullValue, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Json.NativeFieldInfoPtr_nullValue, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000923 RID: 2339 RVA: 0x00030AB4 File Offset: 0x0002ECB4
		// (set) Token: 0x06000924 RID: 2340 RVA: 0x00030ADF File Offset: 0x0002ECDF
		public unsafe static Regex numberValue
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Json.NativeFieldInfoPtr_numberValue, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Regex>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Json.NativeFieldInfoPtr_numberValue, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000925 RID: 2341 RVA: 0x00030AF4 File Offset: 0x0002ECF4
		// (set) Token: 0x06000926 RID: 2342 RVA: 0x00030B1F File Offset: 0x0002ED1F
		public unsafe static Regex stringValue
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Json.NativeFieldInfoPtr_stringValue, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Regex>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Json.NativeFieldInfoPtr_stringValue, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000927 RID: 2343 RVA: 0x00030B34 File Offset: 0x0002ED34
		// (set) Token: 0x06000928 RID: 2344 RVA: 0x00030B5F File Offset: 0x0002ED5F
		public unsafe static Regex escapePattern
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Json.NativeFieldInfoPtr_escapePattern, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Regex>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Json.NativeFieldInfoPtr_escapePattern, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000641 RID: 1601
		private static readonly IntPtr NativeFieldInfoPtr_startOfString;

		// Token: 0x04000642 RID: 1602
		private static readonly IntPtr NativeFieldInfoPtr_startObject;

		// Token: 0x04000643 RID: 1603
		private static readonly IntPtr NativeFieldInfoPtr_endObject;

		// Token: 0x04000644 RID: 1604
		private static readonly IntPtr NativeFieldInfoPtr_startArray;

		// Token: 0x04000645 RID: 1605
		private static readonly IntPtr NativeFieldInfoPtr_endArray;

		// Token: 0x04000646 RID: 1606
		private static readonly IntPtr NativeFieldInfoPtr_valueSeparator;

		// Token: 0x04000647 RID: 1607
		private static readonly IntPtr NativeFieldInfoPtr_nameSeparator;

		// Token: 0x04000648 RID: 1608
		private static readonly IntPtr NativeFieldInfoPtr_falseValue;

		// Token: 0x04000649 RID: 1609
		private static readonly IntPtr NativeFieldInfoPtr_trueValue;

		// Token: 0x0400064A RID: 1610
		private static readonly IntPtr NativeFieldInfoPtr_nullValue;

		// Token: 0x0400064B RID: 1611
		private static readonly IntPtr NativeFieldInfoPtr_numberValue;

		// Token: 0x0400064C RID: 1612
		private static readonly IntPtr NativeFieldInfoPtr_stringValue;

		// Token: 0x0400064D RID: 1613
		private static readonly IntPtr NativeFieldInfoPtr_escapePattern;

		// Token: 0x0400064E RID: 1614
		private static readonly IntPtr NativeMethodInfoPtr_Parse_Public_Static_Object_String_0;

		// Token: 0x0400064F RID: 1615
		private static readonly IntPtr NativeMethodInfoPtr_Encode_Public_Static_String_IDictionary_2_String_Object_0;

		// Token: 0x04000650 RID: 1616
		private static readonly IntPtr NativeMethodInfoPtr_Encode_Public_Static_String_IList_1_Object_0;

		// Token: 0x04000651 RID: 1617
		private static readonly IntPtr NativeMethodInfoPtr_Encode_Public_Static_String_Object_0;

		// Token: 0x04000652 RID: 1618
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020000F6 RID: 246
		public class JsonStringParser : Object
		{
			// Token: 0x1700027F RID: 639
			// (get) Token: 0x06000929 RID: 2345 RVA: 0x00030B74 File Offset: 0x0002ED74
			// (set) Token: 0x0600092A RID: 2346 RVA: 0x00030BC0 File Offset: 0x0002EDC0
			public unsafe string Input
			{
				[CallerCount(55)]
				[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Json.JsonStringParser.NativeMethodInfoPtr_get_Input_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Json.JsonStringParser.NativeMethodInfoPtr_set_Input_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000280 RID: 640
			// (get) Token: 0x0600092B RID: 2347 RVA: 0x00030C1C File Offset: 0x0002EE1C
			// (set) Token: 0x0600092C RID: 2348 RVA: 0x00030C74 File Offset: 0x0002EE74
			public unsafe Il2CppStructArray<char> InputAsArray
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Json.JsonStringParser.NativeMethodInfoPtr_get_InputAsArray_Public_get_Il2CppStructArray_1_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr3) : null;
				}
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Json.JsonStringParser.NativeMethodInfoPtr_set_InputAsArray_Private_set_Void_Il2CppStructArray_1_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000281 RID: 641
			// (get) Token: 0x0600092D RID: 2349 RVA: 0x00030CD0 File Offset: 0x0002EED0
			// (set) Token: 0x0600092E RID: 2350 RVA: 0x00030D20 File Offset: 0x0002EF20
			public unsafe int CurrentIndex
			{
				[CallerCount(16)]
				[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Json.JsonStringParser.NativeMethodInfoPtr_get_CurrentIndex_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(0)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Json.JsonStringParser.NativeMethodInfoPtr_set_CurrentIndex_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x0600092F RID: 2351 RVA: 0x00030D74 File Offset: 0x0002EF74
			[CallerCount(0)]
			public unsafe void Skip(int skip)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref skip;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Json.JsonStringParser.NativeMethodInfoPtr_Skip_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000930 RID: 2352 RVA: 0x00030DC8 File Offset: 0x0002EFC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021521, XrefRangeEnd = 1021526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe JsonStringParser(string input)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Json.JsonStringParser>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Json.JsonStringParser.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000931 RID: 2353 RVA: 0x00030E2C File Offset: 0x0002F02C
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1021572, RefRangeEnd = 1021575, XrefRangeStart = 1021526, XrefRangeEnd = 1021572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool ParseObject(out Object output)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr = 0;
					ptr2 = &intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Json.JsonStringParser.NativeMethodInfoPtr_ParseObject_Internal_Boolean_byref_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					IntPtr intPtr4 = intPtr;
					output = ((intPtr4 == 0) ? null : new Object(intPtr4));
					return *IL2CPP.il2cpp_object_unbox(intPtr2);
				}
			}

			// Token: 0x06000932 RID: 2354 RVA: 0x00030EAC File Offset: 0x0002F0AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021575, XrefRangeEnd = 1021592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool ParseMember(out Object output)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr = 0;
					ptr2 = &intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Json.JsonStringParser.NativeMethodInfoPtr_ParseMember_Private_Boolean_byref_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					IntPtr intPtr4 = intPtr;
					output = ((intPtr4 == 0) ? null : new Object(intPtr4));
					return *IL2CPP.il2cpp_object_unbox(intPtr2);
				}
			}

			// Token: 0x06000933 RID: 2355 RVA: 0x00030F2C File Offset: 0x0002F12C
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1021618, RefRangeEnd = 1021621, XrefRangeStart = 1021592, XrefRangeEnd = 1021618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool ParseArray(out Object output)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr = 0;
					ptr2 = &intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Json.JsonStringParser.NativeMethodInfoPtr_ParseArray_Internal_Boolean_byref_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					IntPtr intPtr4 = intPtr;
					output = ((intPtr4 == 0) ? null : new Object(intPtr4));
					return *IL2CPP.il2cpp_object_unbox(intPtr2);
				}
			}

			// Token: 0x06000934 RID: 2356 RVA: 0x00030FAC File Offset: 0x0002F1AC
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1021638, RefRangeEnd = 1021641, XrefRangeStart = 1021621, XrefRangeEnd = 1021638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool ParseValue(out Object output)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr = 0;
					ptr2 = &intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Json.JsonStringParser.NativeMethodInfoPtr_ParseValue_Private_Boolean_byref_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					IntPtr intPtr4 = intPtr;
					output = ((intPtr4 == 0) ? null : new Object(intPtr4));
					return *IL2CPP.il2cpp_object_unbox(intPtr2);
				}
			}

			// Token: 0x06000935 RID: 2357 RVA: 0x0003102C File Offset: 0x0002F22C
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1021705, RefRangeEnd = 1021708, XrefRangeStart = 1021641, XrefRangeEnd = 1021705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool ParseString(out Object output)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr = 0;
					ptr2 = &intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Json.JsonStringParser.NativeMethodInfoPtr_ParseString_Private_Boolean_byref_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					IntPtr intPtr4 = intPtr;
					output = ((intPtr4 == 0) ? null : new Object(intPtr4));
					return *IL2CPP.il2cpp_object_unbox(intPtr2);
				}
			}

			// Token: 0x06000936 RID: 2358 RVA: 0x000310AC File Offset: 0x0002F2AC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1021741, RefRangeEnd = 1021742, XrefRangeStart = 1021708, XrefRangeEnd = 1021741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool ParseNumber(out Object output)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr = 0;
					ptr2 = &intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Json.JsonStringParser.NativeMethodInfoPtr_ParseNumber_Private_Boolean_byref_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					IntPtr intPtr4 = intPtr;
					output = ((intPtr4 == 0) ? null : new Object(intPtr4));
					return *IL2CPP.il2cpp_object_unbox(intPtr2);
				}
			}

			// Token: 0x06000937 RID: 2359 RVA: 0x0003112C File Offset: 0x0002F32C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021742, XrefRangeEnd = 1021747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Accept(Regex matcher, out Match match)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(matcher);
				}
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Json.JsonStringParser.NativeMethodInfoPtr_Accept_Private_Boolean_Regex_byref_Match_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				match = ((intPtr4 == 0) ? null : new Match(intPtr4));
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}

			// Token: 0x06000938 RID: 2360 RVA: 0x000311C4 File Offset: 0x0002F3C4
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 1021748, RefRangeEnd = 1021756, XrefRangeStart = 1021747, XrefRangeEnd = 1021748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Accept(char condition)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref condition;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Json.JsonStringParser.NativeMethodInfoPtr_Accept_Private_Boolean_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000939 RID: 2361 RVA: 0x00031228 File Offset: 0x0002F428
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021756, XrefRangeEnd = 1021757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Accept(Il2CppStructArray<char> condition)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(condition);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Json.JsonStringParser.NativeMethodInfoPtr_Accept_Private_Boolean_Il2CppStructArray_1_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600093A RID: 2362 RVA: 0x00031290 File Offset: 0x0002F490
			// Note: this type is marked as 'beforefieldinit'.
			static JsonStringParser()
			{
				Il2CppClassPointerStore<Json.JsonStringParser>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Json>.NativeClassPtr, "JsonStringParser");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Json.JsonStringParser>.NativeClassPtr);
				Json.JsonStringParser.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Json.JsonStringParser>.NativeClassPtr, "<Input>k__BackingField");
				Json.JsonStringParser.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Json.JsonStringParser>.NativeClassPtr, "<InputAsArray>k__BackingField");
				Json.JsonStringParser.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Json.JsonStringParser>.NativeClassPtr, "<CurrentIndex>k__BackingField");
				Json.JsonStringParser.NativeMethodInfoPtr_get_Input_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Json.JsonStringParser>.NativeClassPtr, 100664402);
				Json.JsonStringParser.NativeMethodInfoPtr_set_Input_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Json.JsonStringParser>.NativeClassPtr, 100664403);
				Json.JsonStringParser.NativeMethodInfoPtr_get_InputAsArray_Public_get_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Json.JsonStringParser>.NativeClassPtr, 100664404);
				Json.JsonStringParser.NativeMethodInfoPtr_set_InputAsArray_Private_set_Void_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Json.JsonStringParser>.NativeClassPtr, 100664405);
				Json.JsonStringParser.NativeMethodInfoPtr_get_CurrentIndex_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Json.JsonStringParser>.NativeClassPtr, 100664406);
				Json.JsonStringParser.NativeMethodInfoPtr_set_CurrentIndex_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Json.JsonStringParser>.NativeClassPtr, 100664407);
				Json.JsonStringParser.NativeMethodInfoPtr_Skip_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Json.JsonStringParser>.NativeClassPtr, 100664408);
				Json.JsonStringParser.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Json.JsonStringParser>.NativeClassPtr, 100664409);
				Json.JsonStringParser.NativeMethodInfoPtr_ParseObject_Internal_Boolean_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Json.JsonStringParser>.NativeClassPtr, 100664410);
				Json.JsonStringParser.NativeMethodInfoPtr_ParseMember_Private_Boolean_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Json.JsonStringParser>.NativeClassPtr, 100664411);
				Json.JsonStringParser.NativeMethodInfoPtr_ParseArray_Internal_Boolean_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Json.JsonStringParser>.NativeClassPtr, 100664412);
				Json.JsonStringParser.NativeMethodInfoPtr_ParseValue_Private_Boolean_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Json.JsonStringParser>.NativeClassPtr, 100664413);
				Json.JsonStringParser.NativeMethodInfoPtr_ParseString_Private_Boolean_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Json.JsonStringParser>.NativeClassPtr, 100664414);
				Json.JsonStringParser.NativeMethodInfoPtr_ParseNumber_Private_Boolean_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Json.JsonStringParser>.NativeClassPtr, 100664415);
				Json.JsonStringParser.NativeMethodInfoPtr_Accept_Private_Boolean_Regex_byref_Match_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Json.JsonStringParser>.NativeClassPtr, 100664416);
				Json.JsonStringParser.NativeMethodInfoPtr_Accept_Private_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Json.JsonStringParser>.NativeClassPtr, 100664417);
				Json.JsonStringParser.NativeMethodInfoPtr_Accept_Private_Boolean_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Json.JsonStringParser>.NativeClassPtr, 100664418);
			}

			// Token: 0x0600093B RID: 2363 RVA: 0x00002409 File Offset: 0x00000609
			public JsonStringParser(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700027C RID: 636
			// (get) Token: 0x0600093C RID: 2364 RVA: 0x0003144C File Offset: 0x0002F64C
			// (set) Token: 0x0600093D RID: 2365 RVA: 0x00031475 File Offset: 0x0002F675
			public unsafe string field_Private_String_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Json.JsonStringParser.NativeFieldInfoPtr_field_Private_String_0);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Json.JsonStringParser.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700027D RID: 637
			// (get) Token: 0x0600093E RID: 2366 RVA: 0x0003149C File Offset: 0x0002F69C
			// (set) Token: 0x0600093F RID: 2367 RVA: 0x000314D0 File Offset: 0x0002F6D0
			public unsafe Il2CppStructArray<char> field_Private_Il2CppStructArray_1_Char_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Json.JsonStringParser.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Char_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Json.JsonStringParser.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Char_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700027E RID: 638
			// (get) Token: 0x06000940 RID: 2368 RVA: 0x000314F8 File Offset: 0x0002F6F8
			// (set) Token: 0x06000941 RID: 2369 RVA: 0x00031520 File Offset: 0x0002F720
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Json.JsonStringParser.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Json.JsonStringParser.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x04000653 RID: 1619
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

			// Token: 0x04000654 RID: 1620
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Char_0;

			// Token: 0x04000655 RID: 1621
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04000656 RID: 1622
			private static readonly IntPtr NativeMethodInfoPtr_get_Input_Public_get_String_0;

			// Token: 0x04000657 RID: 1623
			private static readonly IntPtr NativeMethodInfoPtr_set_Input_Private_set_Void_String_0;

			// Token: 0x04000658 RID: 1624
			private static readonly IntPtr NativeMethodInfoPtr_get_InputAsArray_Public_get_Il2CppStructArray_1_Char_0;

			// Token: 0x04000659 RID: 1625
			private static readonly IntPtr NativeMethodInfoPtr_set_InputAsArray_Private_set_Void_Il2CppStructArray_1_Char_0;

			// Token: 0x0400065A RID: 1626
			private static readonly IntPtr NativeMethodInfoPtr_get_CurrentIndex_Public_get_Int32_0;

			// Token: 0x0400065B RID: 1627
			private static readonly IntPtr NativeMethodInfoPtr_set_CurrentIndex_Private_set_Void_Int32_0;

			// Token: 0x0400065C RID: 1628
			private static readonly IntPtr NativeMethodInfoPtr_Skip_Public_Void_Int32_0;

			// Token: 0x0400065D RID: 1629
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

			// Token: 0x0400065E RID: 1630
			private static readonly IntPtr NativeMethodInfoPtr_ParseObject_Internal_Boolean_byref_Object_0;

			// Token: 0x0400065F RID: 1631
			private static readonly IntPtr NativeMethodInfoPtr_ParseMember_Private_Boolean_byref_Object_0;

			// Token: 0x04000660 RID: 1632
			private static readonly IntPtr NativeMethodInfoPtr_ParseArray_Internal_Boolean_byref_Object_0;

			// Token: 0x04000661 RID: 1633
			private static readonly IntPtr NativeMethodInfoPtr_ParseValue_Private_Boolean_byref_Object_0;

			// Token: 0x04000662 RID: 1634
			private static readonly IntPtr NativeMethodInfoPtr_ParseString_Private_Boolean_byref_Object_0;

			// Token: 0x04000663 RID: 1635
			private static readonly IntPtr NativeMethodInfoPtr_ParseNumber_Private_Boolean_byref_Object_0;

			// Token: 0x04000664 RID: 1636
			private static readonly IntPtr NativeMethodInfoPtr_Accept_Private_Boolean_Regex_byref_Match_0;

			// Token: 0x04000665 RID: 1637
			private static readonly IntPtr NativeMethodInfoPtr_Accept_Private_Boolean_Char_0;

			// Token: 0x04000666 RID: 1638
			private static readonly IntPtr NativeMethodInfoPtr_Accept_Private_Boolean_Il2CppStructArray_1_Char_0;
		}

		// Token: 0x020000F7 RID: 247
		[ObfuscatedName("Parse.Common.Internal.Json/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObMaUnique : Object
		{
			// Token: 0x06000942 RID: 2370 RVA: 0x00031544 File Offset: 0x0002F744
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObMaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Json.ObjectCompilerGeneratedNPrivateSealedObMaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Json.ObjectCompilerGeneratedNPrivateSealedObMaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000943 RID: 2371 RVA: 0x00031590 File Offset: 0x0002F790
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021757, XrefRangeEnd = 1021769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _Encode_b__17_0(Match m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Json.ObjectCompilerGeneratedNPrivateSealedObMaUnique.NativeMethodInfoPtr__Encode_b__17_0_Internal_String_Match_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06000944 RID: 2372 RVA: 0x000315F4 File Offset: 0x0002F7F4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObMaUnique()
			{
				Il2CppClassPointerStore<Json.ObjectCompilerGeneratedNPrivateSealedObMaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Json>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Json.ObjectCompilerGeneratedNPrivateSealedObMaUnique>.NativeClassPtr);
				Json.ObjectCompilerGeneratedNPrivateSealedObMaUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Json.ObjectCompilerGeneratedNPrivateSealedObMaUnique>.NativeClassPtr, "<>9");
				Json.ObjectCompilerGeneratedNPrivateSealedObMaUnique.NativeFieldInfoPtr___9__17_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Json.ObjectCompilerGeneratedNPrivateSealedObMaUnique>.NativeClassPtr, "<>9__17_0");
				Json.ObjectCompilerGeneratedNPrivateSealedObMaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Json.ObjectCompilerGeneratedNPrivateSealedObMaUnique>.NativeClassPtr, 100664420);
				Json.ObjectCompilerGeneratedNPrivateSealedObMaUnique.NativeMethodInfoPtr__Encode_b__17_0_Internal_String_Match_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Json.ObjectCompilerGeneratedNPrivateSealedObMaUnique>.NativeClassPtr, 100664421);
			}

			// Token: 0x06000945 RID: 2373 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedObMaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000282 RID: 642
			// (get) Token: 0x06000946 RID: 2374 RVA: 0x00031670 File Offset: 0x0002F870
			// (set) Token: 0x06000947 RID: 2375 RVA: 0x0003169B File Offset: 0x0002F89B
			public unsafe static Json.ObjectCompilerGeneratedNPrivateSealedObMaUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Json.ObjectCompilerGeneratedNPrivateSealedObMaUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Json.ObjectCompilerGeneratedNPrivateSealedObMaUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Json.ObjectCompilerGeneratedNPrivateSealedObMaUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000283 RID: 643
			// (get) Token: 0x06000948 RID: 2376 RVA: 0x000316B0 File Offset: 0x0002F8B0
			// (set) Token: 0x06000949 RID: 2377 RVA: 0x000316DB File Offset: 0x0002F8DB
			public unsafe static MatchEvaluator __9__17_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Json.ObjectCompilerGeneratedNPrivateSealedObMaUnique.NativeFieldInfoPtr___9__17_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MatchEvaluator>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Json.ObjectCompilerGeneratedNPrivateSealedObMaUnique.NativeFieldInfoPtr___9__17_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000667 RID: 1639
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000668 RID: 1640
			private static readonly IntPtr NativeFieldInfoPtr___9__17_0;

			// Token: 0x04000669 RID: 1641
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400066A RID: 1642
			private static readonly IntPtr NativeMethodInfoPtr__Encode_b__17_0_Internal_String_Match_0;
		}
	}
}

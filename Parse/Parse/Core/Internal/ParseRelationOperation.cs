using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Parse.Core.Internal
{
	// Token: 0x02000143 RID: 323
	public class ParseRelationOperation : Object
	{
		// Token: 0x06000C34 RID: 3124 RVA: 0x00040C38 File Offset: 0x0003EE38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027643, XrefRangeEnd = 1027663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseRelationOperation(IEnumerable<string> adds, IEnumerable<string> removes, string targetClassName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseRelationOperation>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(adds);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(removes);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(targetClassName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseRelationOperation.NativeMethodInfoPtr__ctor_Private_Void_IEnumerable_1_String_IEnumerable_1_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C35 RID: 3125 RVA: 0x00040CCC File Offset: 0x0003EECC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1027714, RefRangeEnd = 1027716, XrefRangeStart = 1027663, XrefRangeEnd = 1027714, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseRelationOperation(IEnumerable<ParseObject> adds, IEnumerable<ParseObject> removes)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseRelationOperation>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(adds);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(removes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseRelationOperation.NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_ParseObject_IEnumerable_1_ParseObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C36 RID: 3126 RVA: 0x00040D48 File Offset: 0x0003EF48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027716, XrefRangeEnd = 1027788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object Encode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseRelationOperation.NativeMethodInfoPtr_Encode_Public_Virtual_Final_New_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000C37 RID: 3127 RVA: 0x00040DA0 File Offset: 0x0003EFA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027788, XrefRangeEnd = 1027829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IParseFieldOperation MergeWithPrevious(IParseFieldOperation previous)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(previous);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseRelationOperation.NativeMethodInfoPtr_MergeWithPrevious_Public_Virtual_Final_New_IParseFieldOperation_IParseFieldOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseFieldOperation>(intPtr3) : null;
			}
		}

		// Token: 0x06000C38 RID: 3128 RVA: 0x00040E10 File Offset: 0x0003F010
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027829, XrefRangeEnd = 1027835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseRelationOperation.NativeMethodInfoPtr_Apply_Public_Virtual_Final_New_Object_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06000C39 RID: 3129 RVA: 0x00040E98 File Offset: 0x0003F098
		public unsafe string TargetClassName
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseRelationOperation.NativeMethodInfoPtr_get_TargetClassName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000C3A RID: 3130 RVA: 0x00040EE4 File Offset: 0x0003F0E4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1027877, RefRangeEnd = 1027879, XrefRangeStart = 1027835, XrefRangeEnd = 1027877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<string> IdsFromObjects(IEnumerable<ParseObject> objects)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objects);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseRelationOperation.NativeMethodInfoPtr_IdsFromObjects_Private_IEnumerable_1_String_IEnumerable_1_ParseObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<string>>(intPtr3) : null;
			}
		}

		// Token: 0x06000C3B RID: 3131 RVA: 0x00040F54 File Offset: 0x0003F154
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027879, XrefRangeEnd = 1027892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object _Encode_b__5_0(string id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseRelationOperation.NativeMethodInfoPtr__Encode_b__5_0_Private_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000C3C RID: 3132 RVA: 0x00040FC4 File Offset: 0x0003F1C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027892, XrefRangeEnd = 1027905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object _Encode_b__5_1(string id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseRelationOperation.NativeMethodInfoPtr__Encode_b__5_1_Private_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000C3D RID: 3133 RVA: 0x00041034 File Offset: 0x0003F234
		// Note: this type is marked as 'beforefieldinit'.
		static ParseRelationOperation()
		{
			Il2CppClassPointerStore<ParseRelationOperation>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "ParseRelationOperation");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseRelationOperation>.NativeClassPtr);
			ParseRelationOperation.NativeFieldInfoPtr_adds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRelationOperation>.NativeClassPtr, "adds");
			ParseRelationOperation.NativeFieldInfoPtr_removes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRelationOperation>.NativeClassPtr, "removes");
			ParseRelationOperation.NativeFieldInfoPtr_targetClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRelationOperation>.NativeClassPtr, "targetClassName");
			ParseRelationOperation.NativeMethodInfoPtr__ctor_Private_Void_IEnumerable_1_String_IEnumerable_1_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseRelationOperation>.NativeClassPtr, 100664797);
			ParseRelationOperation.NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_ParseObject_IEnumerable_1_ParseObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseRelationOperation>.NativeClassPtr, 100664798);
			ParseRelationOperation.NativeMethodInfoPtr_Encode_Public_Virtual_Final_New_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseRelationOperation>.NativeClassPtr, 100664799);
			ParseRelationOperation.NativeMethodInfoPtr_MergeWithPrevious_Public_Virtual_Final_New_IParseFieldOperation_IParseFieldOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseRelationOperation>.NativeClassPtr, 100664800);
			ParseRelationOperation.NativeMethodInfoPtr_Apply_Public_Virtual_Final_New_Object_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseRelationOperation>.NativeClassPtr, 100664801);
			ParseRelationOperation.NativeMethodInfoPtr_get_TargetClassName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseRelationOperation>.NativeClassPtr, 100664802);
			ParseRelationOperation.NativeMethodInfoPtr_IdsFromObjects_Private_IEnumerable_1_String_IEnumerable_1_ParseObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseRelationOperation>.NativeClassPtr, 100664803);
			ParseRelationOperation.NativeMethodInfoPtr__Encode_b__5_0_Private_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseRelationOperation>.NativeClassPtr, 100664804);
			ParseRelationOperation.NativeMethodInfoPtr__Encode_b__5_1_Private_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseRelationOperation>.NativeClassPtr, 100664805);
		}

		// Token: 0x06000C3E RID: 3134 RVA: 0x00002409 File Offset: 0x00000609
		public ParseRelationOperation(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06000C3F RID: 3135 RVA: 0x00041154 File Offset: 0x0003F354
		// (set) Token: 0x06000C40 RID: 3136 RVA: 0x00041188 File Offset: 0x0003F388
		public unsafe IList<string> adds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRelationOperation.NativeFieldInfoPtr_adds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IList<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRelationOperation.NativeFieldInfoPtr_adds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06000C41 RID: 3137 RVA: 0x000411B0 File Offset: 0x0003F3B0
		// (set) Token: 0x06000C42 RID: 3138 RVA: 0x000411E4 File Offset: 0x0003F3E4
		public unsafe IList<string> removes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRelationOperation.NativeFieldInfoPtr_removes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IList<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRelationOperation.NativeFieldInfoPtr_removes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06000C43 RID: 3139 RVA: 0x0004120C File Offset: 0x0003F40C
		// (set) Token: 0x06000C44 RID: 3140 RVA: 0x00041235 File Offset: 0x0003F435
		public unsafe string targetClassName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRelationOperation.NativeFieldInfoPtr_targetClassName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseRelationOperation.NativeFieldInfoPtr_targetClassName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400084E RID: 2126
		private static readonly IntPtr NativeFieldInfoPtr_adds;

		// Token: 0x0400084F RID: 2127
		private static readonly IntPtr NativeFieldInfoPtr_removes;

		// Token: 0x04000850 RID: 2128
		private static readonly IntPtr NativeFieldInfoPtr_targetClassName;

		// Token: 0x04000851 RID: 2129
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_IEnumerable_1_String_IEnumerable_1_String_String_0;

		// Token: 0x04000852 RID: 2130
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_ParseObject_IEnumerable_1_ParseObject_0;

		// Token: 0x04000853 RID: 2131
		private static readonly IntPtr NativeMethodInfoPtr_Encode_Public_Virtual_Final_New_Object_0;

		// Token: 0x04000854 RID: 2132
		private static readonly IntPtr NativeMethodInfoPtr_MergeWithPrevious_Public_Virtual_Final_New_IParseFieldOperation_IParseFieldOperation_0;

		// Token: 0x04000855 RID: 2133
		private static readonly IntPtr NativeMethodInfoPtr_Apply_Public_Virtual_Final_New_Object_Object_String_0;

		// Token: 0x04000856 RID: 2134
		private static readonly IntPtr NativeMethodInfoPtr_get_TargetClassName_Public_get_String_0;

		// Token: 0x04000857 RID: 2135
		private static readonly IntPtr NativeMethodInfoPtr_IdsFromObjects_Private_IEnumerable_1_String_IEnumerable_1_ParseObject_0;

		// Token: 0x04000858 RID: 2136
		private static readonly IntPtr NativeMethodInfoPtr__Encode_b__5_0_Private_Object_String_0;

		// Token: 0x04000859 RID: 2137
		private static readonly IntPtr NativeMethodInfoPtr__Encode_b__5_1_Private_Object_String_0;

		// Token: 0x02000144 RID: 324
		[ObfuscatedName("Parse.Core.Internal.ParseRelationOperation/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2PaStFu2PaStUnique : Object
		{
			// Token: 0x06000C45 RID: 3141 RVA: 0x0004125C File Offset: 0x0003F45C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2PaStFu2PaStUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseRelationOperation.ObjectCompilerGeneratedNPrivateSealedObFu2PaStFu2PaStUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseRelationOperation.ObjectCompilerGeneratedNPrivateSealedObFu2PaStFu2PaStUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000C46 RID: 3142 RVA: 0x000412A8 File Offset: 0x0003F4A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string __ctor_b__4_0(ParseObject o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseRelationOperation.ObjectCompilerGeneratedNPrivateSealedObFu2PaStFu2PaStUnique.NativeMethodInfoPtr___ctor_b__4_0_Internal_String_ParseObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06000C47 RID: 3143 RVA: 0x0004130C File Offset: 0x0003F50C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _IdsFromObjects_b__10_0(ParseObject o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseRelationOperation.ObjectCompilerGeneratedNPrivateSealedObFu2PaStFu2PaStUnique.NativeMethodInfoPtr__IdsFromObjects_b__10_0_Internal_String_ParseObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06000C48 RID: 3144 RVA: 0x00041370 File Offset: 0x0003F570
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2PaStFu2PaStUnique()
			{
				Il2CppClassPointerStore<ParseRelationOperation.ObjectCompilerGeneratedNPrivateSealedObFu2PaStFu2PaStUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseRelationOperation>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseRelationOperation.ObjectCompilerGeneratedNPrivateSealedObFu2PaStFu2PaStUnique>.NativeClassPtr);
				ParseRelationOperation.ObjectCompilerGeneratedNPrivateSealedObFu2PaStFu2PaStUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRelationOperation.ObjectCompilerGeneratedNPrivateSealedObFu2PaStFu2PaStUnique>.NativeClassPtr, "<>9");
				ParseRelationOperation.ObjectCompilerGeneratedNPrivateSealedObFu2PaStFu2PaStUnique.NativeFieldInfoPtr___9__4_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRelationOperation.ObjectCompilerGeneratedNPrivateSealedObFu2PaStFu2PaStUnique>.NativeClassPtr, "<>9__4_0");
				ParseRelationOperation.ObjectCompilerGeneratedNPrivateSealedObFu2PaStFu2PaStUnique.NativeFieldInfoPtr___9__10_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRelationOperation.ObjectCompilerGeneratedNPrivateSealedObFu2PaStFu2PaStUnique>.NativeClassPtr, "<>9__10_0");
				ParseRelationOperation.ObjectCompilerGeneratedNPrivateSealedObFu2PaStFu2PaStUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseRelationOperation.ObjectCompilerGeneratedNPrivateSealedObFu2PaStFu2PaStUnique>.NativeClassPtr, 100664807);
				ParseRelationOperation.ObjectCompilerGeneratedNPrivateSealedObFu2PaStFu2PaStUnique.NativeMethodInfoPtr___ctor_b__4_0_Internal_String_ParseObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseRelationOperation.ObjectCompilerGeneratedNPrivateSealedObFu2PaStFu2PaStUnique>.NativeClassPtr, 100664808);
				ParseRelationOperation.ObjectCompilerGeneratedNPrivateSealedObFu2PaStFu2PaStUnique.NativeMethodInfoPtr__IdsFromObjects_b__10_0_Internal_String_ParseObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseRelationOperation.ObjectCompilerGeneratedNPrivateSealedObFu2PaStFu2PaStUnique>.NativeClassPtr, 100664809);
			}

			// Token: 0x06000C49 RID: 3145 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedObFu2PaStFu2PaStUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000332 RID: 818
			// (get) Token: 0x06000C4A RID: 3146 RVA: 0x00041414 File Offset: 0x0003F614
			// (set) Token: 0x06000C4B RID: 3147 RVA: 0x0004143F File Offset: 0x0003F63F
			public unsafe static ParseRelationOperation.ObjectCompilerGeneratedNPrivateSealedObFu2PaStFu2PaStUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseRelationOperation.ObjectCompilerGeneratedNPrivateSealedObFu2PaStFu2PaStUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseRelationOperation.ObjectCompilerGeneratedNPrivateSealedObFu2PaStFu2PaStUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseRelationOperation.ObjectCompilerGeneratedNPrivateSealedObFu2PaStFu2PaStUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000333 RID: 819
			// (get) Token: 0x06000C4C RID: 3148 RVA: 0x00041454 File Offset: 0x0003F654
			// (set) Token: 0x06000C4D RID: 3149 RVA: 0x0004147F File Offset: 0x0003F67F
			public unsafe static Func<ParseObject, string> __9__4_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseRelationOperation.ObjectCompilerGeneratedNPrivateSealedObFu2PaStFu2PaStUnique.NativeFieldInfoPtr___9__4_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ParseObject, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseRelationOperation.ObjectCompilerGeneratedNPrivateSealedObFu2PaStFu2PaStUnique.NativeFieldInfoPtr___9__4_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000334 RID: 820
			// (get) Token: 0x06000C4E RID: 3150 RVA: 0x00041494 File Offset: 0x0003F694
			// (set) Token: 0x06000C4F RID: 3151 RVA: 0x000414BF File Offset: 0x0003F6BF
			public unsafe static Func<ParseObject, string> __9__10_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseRelationOperation.ObjectCompilerGeneratedNPrivateSealedObFu2PaStFu2PaStUnique.NativeFieldInfoPtr___9__10_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ParseObject, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseRelationOperation.ObjectCompilerGeneratedNPrivateSealedObFu2PaStFu2PaStUnique.NativeFieldInfoPtr___9__10_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400085A RID: 2138
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400085B RID: 2139
			private static readonly IntPtr NativeFieldInfoPtr___9__4_0;

			// Token: 0x0400085C RID: 2140
			private static readonly IntPtr NativeFieldInfoPtr___9__10_0;

			// Token: 0x0400085D RID: 2141
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400085E RID: 2142
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__4_0_Internal_String_ParseObject_0;

			// Token: 0x0400085F RID: 2143
			private static readonly IntPtr NativeMethodInfoPtr__IdsFromObjects_b__10_0_Internal_String_ParseObject_0;
		}
	}
}

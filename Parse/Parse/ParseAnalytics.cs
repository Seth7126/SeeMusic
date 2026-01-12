using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Threading.Tasks;
using Parse.Analytics.Internal;
using Parse.Core.Internal;

namespace Parse
{
	// Token: 0x0200000E RID: 14
	public class ParseAnalytics : Object
	{
		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00005A0C File Offset: 0x00003C0C
		public unsafe static IParseAnalyticsController AnalyticsController
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1008538, RefRangeEnd = 1008540, XrefRangeStart = 1008530, XrefRangeEnd = 1008538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseAnalytics.NativeMethodInfoPtr_get_AnalyticsController_Internal_Static_get_IParseAnalyticsController_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseAnalyticsController>(intPtr3) : null;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600008F RID: 143 RVA: 0x00005A54 File Offset: 0x00003C54
		public unsafe static IParseCurrentUserController CurrentUserController
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1008551, RefRangeEnd = 1008554, XrefRangeStart = 1008540, XrefRangeEnd = 1008551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseAnalytics.NativeMethodInfoPtr_get_CurrentUserController_Internal_Static_get_IParseCurrentUserController_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseCurrentUserController>(intPtr3) : null;
			}
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00005A9C File Offset: 0x00003C9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008554, XrefRangeEnd = 1008578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task TrackAppOpenedAsync()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseAnalytics.NativeMethodInfoPtr_TrackAppOpenedAsync_Public_Static_Task_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00005AE4 File Offset: 0x00003CE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008578, XrefRangeEnd = 1008579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task TrackEventAsync(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseAnalytics.NativeMethodInfoPtr_TrackEventAsync_Public_Static_Task_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00005B44 File Offset: 0x00003D44
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1008612, RefRangeEnd = 1008613, XrefRangeStart = 1008579, XrefRangeEnd = 1008612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task TrackEventAsync(string name, IDictionary<string, string> dimensions)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dimensions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseAnalytics.NativeMethodInfoPtr_TrackEventAsync_Public_Static_Task_String_IDictionary_2_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00005BBC File Offset: 0x00003DBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008613, XrefRangeEnd = 1008637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task TrackAppOpenedWithPushHashAsync(string pushHash = null)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(pushHash);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseAnalytics.NativeMethodInfoPtr_TrackAppOpenedWithPushHashAsync_Private_Static_Task_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00005C1C File Offset: 0x00003E1C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseAnalytics()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseAnalytics>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseAnalytics.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00005C68 File Offset: 0x00003E68
		// Note: this type is marked as 'beforefieldinit'.
		static ParseAnalytics()
		{
			Il2CppClassPointerStore<ParseAnalytics>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse", "ParseAnalytics");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseAnalytics>.NativeClassPtr);
			ParseAnalytics.NativeMethodInfoPtr_get_AnalyticsController_Internal_Static_get_IParseAnalyticsController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseAnalytics>.NativeClassPtr, 100663373);
			ParseAnalytics.NativeMethodInfoPtr_get_CurrentUserController_Internal_Static_get_IParseCurrentUserController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseAnalytics>.NativeClassPtr, 100663374);
			ParseAnalytics.NativeMethodInfoPtr_TrackAppOpenedAsync_Public_Static_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseAnalytics>.NativeClassPtr, 100663375);
			ParseAnalytics.NativeMethodInfoPtr_TrackEventAsync_Public_Static_Task_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseAnalytics>.NativeClassPtr, 100663376);
			ParseAnalytics.NativeMethodInfoPtr_TrackEventAsync_Public_Static_Task_String_IDictionary_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseAnalytics>.NativeClassPtr, 100663377);
			ParseAnalytics.NativeMethodInfoPtr_TrackAppOpenedWithPushHashAsync_Private_Static_Task_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseAnalytics>.NativeClassPtr, 100663378);
			ParseAnalytics.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseAnalytics>.NativeClassPtr, 100663379);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00002409 File Offset: 0x00000609
		public ParseAnalytics(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000065 RID: 101
		private static readonly IntPtr NativeMethodInfoPtr_get_AnalyticsController_Internal_Static_get_IParseAnalyticsController_0;

		// Token: 0x04000066 RID: 102
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentUserController_Internal_Static_get_IParseCurrentUserController_0;

		// Token: 0x04000067 RID: 103
		private static readonly IntPtr NativeMethodInfoPtr_TrackAppOpenedAsync_Public_Static_Task_0;

		// Token: 0x04000068 RID: 104
		private static readonly IntPtr NativeMethodInfoPtr_TrackEventAsync_Public_Static_Task_String_0;

		// Token: 0x04000069 RID: 105
		private static readonly IntPtr NativeMethodInfoPtr_TrackEventAsync_Public_Static_Task_String_IDictionary_2_String_String_0;

		// Token: 0x0400006A RID: 106
		private static readonly IntPtr NativeMethodInfoPtr_TrackAppOpenedWithPushHashAsync_Private_Static_Task_String_0;

		// Token: 0x0400006B RID: 107
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200000F RID: 15
		[ObfuscatedName("Parse.ParseAnalytics/<>c__DisplayClass6_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStnaID2diStStUnique : Object
		{
			// Token: 0x06000097 RID: 151 RVA: 0x00005D24 File Offset: 0x00003F24
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStnaID2diStStUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseAnalytics.ObjectCompilerGeneratedNPrivateSealedStnaID2diStStUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseAnalytics.ObjectCompilerGeneratedNPrivateSealedStnaID2diStStUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000098 RID: 152 RVA: 0x00005D70 File Offset: 0x00003F70
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008508, XrefRangeEnd = 1008519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _TrackEventAsync_b__0(Task<string> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseAnalytics.ObjectCompilerGeneratedNPrivateSealedStnaID2diStStUnique.NativeMethodInfoPtr__TrackEventAsync_b__0_Internal_Task_Task_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x06000099 RID: 153 RVA: 0x00005DE0 File Offset: 0x00003FE0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStnaID2diStStUnique()
			{
				Il2CppClassPointerStore<ParseAnalytics.ObjectCompilerGeneratedNPrivateSealedStnaID2diStStUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseAnalytics>.NativeClassPtr, "<>c__DisplayClass6_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseAnalytics.ObjectCompilerGeneratedNPrivateSealedStnaID2diStStUnique>.NativeClassPtr);
				ParseAnalytics.ObjectCompilerGeneratedNPrivateSealedStnaID2diStStUnique.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseAnalytics.ObjectCompilerGeneratedNPrivateSealedStnaID2diStStUnique>.NativeClassPtr, "name");
				ParseAnalytics.ObjectCompilerGeneratedNPrivateSealedStnaID2diStStUnique.NativeFieldInfoPtr_dimensions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseAnalytics.ObjectCompilerGeneratedNPrivateSealedStnaID2diStStUnique>.NativeClassPtr, "dimensions");
				ParseAnalytics.ObjectCompilerGeneratedNPrivateSealedStnaID2diStStUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseAnalytics.ObjectCompilerGeneratedNPrivateSealedStnaID2diStStUnique>.NativeClassPtr, 100663380);
				ParseAnalytics.ObjectCompilerGeneratedNPrivateSealedStnaID2diStStUnique.NativeMethodInfoPtr__TrackEventAsync_b__0_Internal_Task_Task_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseAnalytics.ObjectCompilerGeneratedNPrivateSealedStnaID2diStStUnique>.NativeClassPtr, 100663381);
			}

			// Token: 0x0600009A RID: 154 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedStnaID2diStStUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000029 RID: 41
			// (get) Token: 0x0600009B RID: 155 RVA: 0x00005E5C File Offset: 0x0000405C
			// (set) Token: 0x0600009C RID: 156 RVA: 0x00005E85 File Offset: 0x00004085
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseAnalytics.ObjectCompilerGeneratedNPrivateSealedStnaID2diStStUnique.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseAnalytics.ObjectCompilerGeneratedNPrivateSealedStnaID2diStStUnique.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700002A RID: 42
			// (get) Token: 0x0600009D RID: 157 RVA: 0x00005EAC File Offset: 0x000040AC
			// (set) Token: 0x0600009E RID: 158 RVA: 0x00005EE0 File Offset: 0x000040E0
			public unsafe IDictionary<string, string> dimensions
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseAnalytics.ObjectCompilerGeneratedNPrivateSealedStnaID2diStStUnique.NativeFieldInfoPtr_dimensions);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDictionary<string, string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseAnalytics.ObjectCompilerGeneratedNPrivateSealedStnaID2diStStUnique.NativeFieldInfoPtr_dimensions), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400006C RID: 108
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x0400006D RID: 109
			private static readonly IntPtr NativeFieldInfoPtr_dimensions;

			// Token: 0x0400006E RID: 110
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400006F RID: 111
			private static readonly IntPtr NativeMethodInfoPtr__TrackEventAsync_b__0_Internal_Task_Task_1_String_0;
		}

		// Token: 0x02000010 RID: 16
		[ObfuscatedName("Parse.ParseAnalytics/<>c__DisplayClass7_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStpuUnique : Object
		{
			// Token: 0x0600009F RID: 159 RVA: 0x00005F08 File Offset: 0x00004108
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStpuUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseAnalytics.ObjectCompilerGeneratedNPrivateSealedStpuUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseAnalytics.ObjectCompilerGeneratedNPrivateSealedStpuUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000A0 RID: 160 RVA: 0x00005F54 File Offset: 0x00004154
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008519, XrefRangeEnd = 1008530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _TrackAppOpenedWithPushHashAsync_b__0(Task<string> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseAnalytics.ObjectCompilerGeneratedNPrivateSealedStpuUnique.NativeMethodInfoPtr__TrackAppOpenedWithPushHashAsync_b__0_Internal_Task_Task_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x060000A1 RID: 161 RVA: 0x00005FC4 File Offset: 0x000041C4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStpuUnique()
			{
				Il2CppClassPointerStore<ParseAnalytics.ObjectCompilerGeneratedNPrivateSealedStpuUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseAnalytics>.NativeClassPtr, "<>c__DisplayClass7_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseAnalytics.ObjectCompilerGeneratedNPrivateSealedStpuUnique>.NativeClassPtr);
				ParseAnalytics.ObjectCompilerGeneratedNPrivateSealedStpuUnique.NativeFieldInfoPtr_pushHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseAnalytics.ObjectCompilerGeneratedNPrivateSealedStpuUnique>.NativeClassPtr, "pushHash");
				ParseAnalytics.ObjectCompilerGeneratedNPrivateSealedStpuUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseAnalytics.ObjectCompilerGeneratedNPrivateSealedStpuUnique>.NativeClassPtr, 100663382);
				ParseAnalytics.ObjectCompilerGeneratedNPrivateSealedStpuUnique.NativeMethodInfoPtr__TrackAppOpenedWithPushHashAsync_b__0_Internal_Task_Task_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseAnalytics.ObjectCompilerGeneratedNPrivateSealedStpuUnique>.NativeClassPtr, 100663383);
			}

			// Token: 0x060000A2 RID: 162 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedStpuUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700002B RID: 43
			// (get) Token: 0x060000A3 RID: 163 RVA: 0x0000602C File Offset: 0x0000422C
			// (set) Token: 0x060000A4 RID: 164 RVA: 0x00006055 File Offset: 0x00004255
			public unsafe string pushHash
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseAnalytics.ObjectCompilerGeneratedNPrivateSealedStpuUnique.NativeFieldInfoPtr_pushHash);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseAnalytics.ObjectCompilerGeneratedNPrivateSealedStpuUnique.NativeFieldInfoPtr_pushHash), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000070 RID: 112
			private static readonly IntPtr NativeFieldInfoPtr_pushHash;

			// Token: 0x04000071 RID: 113
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000072 RID: 114
			private static readonly IntPtr NativeMethodInfoPtr__TrackAppOpenedWithPushHashAsync_b__0_Internal_Task_Task_1_String_0;
		}
	}
}

using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Net;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Parse.Core.Internal
{
	// Token: 0x02000155 RID: 341
	public class ParseSessionController : Object
	{
		// Token: 0x06000CD2 RID: 3282 RVA: 0x00043C80 File Offset: 0x00041E80
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseSessionController(IParseCommandRunner commandRunner)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseSessionController>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(commandRunner);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseSessionController.NativeMethodInfoPtr__ctor_Public_Void_IParseCommandRunner_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CD3 RID: 3283 RVA: 0x00043CE4 File Offset: 0x00041EE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028481, XrefRangeEnd = 1028511, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task<IObjectState> GetSessionAsync(string sessionToken, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sessionToken);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseSessionController.NativeMethodInfoPtr_GetSessionAsync_Public_Virtual_Final_New_Task_1_IObjectState_String_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IObjectState>>(intPtr3) : null;
		}

		// Token: 0x06000CD4 RID: 3284 RVA: 0x00043D70 File Offset: 0x00041F70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028511, XrefRangeEnd = 1028528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task RevokeAsync(string sessionToken, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sessionToken);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseSessionController.NativeMethodInfoPtr_RevokeAsync_Public_Virtual_Final_New_Task_String_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000CD5 RID: 3285 RVA: 0x00043DFC File Offset: 0x00041FFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028528, XrefRangeEnd = 1028564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task<IObjectState> UpgradeToRevocableSessionAsync(string sessionToken, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sessionToken);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseSessionController.NativeMethodInfoPtr_UpgradeToRevocableSessionAsync_Public_Virtual_Final_New_Task_1_IObjectState_String_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IObjectState>>(intPtr3) : null;
		}

		// Token: 0x06000CD6 RID: 3286 RVA: 0x00043E88 File Offset: 0x00042088
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028564, XrefRangeEnd = 1028568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsRevocableSessionToken(string sessionToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sessionToken);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseSessionController.NativeMethodInfoPtr_IsRevocableSessionToken_Public_Virtual_Final_New_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000CD7 RID: 3287 RVA: 0x00043EF0 File Offset: 0x000420F0
		// Note: this type is marked as 'beforefieldinit'.
		static ParseSessionController()
		{
			Il2CppClassPointerStore<ParseSessionController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "ParseSessionController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseSessionController>.NativeClassPtr);
			ParseSessionController.NativeFieldInfoPtr_commandRunner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseSessionController>.NativeClassPtr, "commandRunner");
			ParseSessionController.NativeMethodInfoPtr__ctor_Public_Void_IParseCommandRunner_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseSessionController>.NativeClassPtr, 100664863);
			ParseSessionController.NativeMethodInfoPtr_GetSessionAsync_Public_Virtual_Final_New_Task_1_IObjectState_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseSessionController>.NativeClassPtr, 100664864);
			ParseSessionController.NativeMethodInfoPtr_RevokeAsync_Public_Virtual_Final_New_Task_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseSessionController>.NativeClassPtr, 100664865);
			ParseSessionController.NativeMethodInfoPtr_UpgradeToRevocableSessionAsync_Public_Virtual_Final_New_Task_1_IObjectState_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseSessionController>.NativeClassPtr, 100664866);
			ParseSessionController.NativeMethodInfoPtr_IsRevocableSessionToken_Public_Virtual_Final_New_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseSessionController>.NativeClassPtr, 100664867);
		}

		// Token: 0x06000CD8 RID: 3288 RVA: 0x00002409 File Offset: 0x00000609
		public ParseSessionController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06000CD9 RID: 3289 RVA: 0x00043F98 File Offset: 0x00042198
		// (set) Token: 0x06000CDA RID: 3290 RVA: 0x00043FCC File Offset: 0x000421CC
		public unsafe IParseCommandRunner commandRunner
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseSessionController.NativeFieldInfoPtr_commandRunner);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IParseCommandRunner>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseSessionController.NativeFieldInfoPtr_commandRunner), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040008B2 RID: 2226
		private static readonly IntPtr NativeFieldInfoPtr_commandRunner;

		// Token: 0x040008B3 RID: 2227
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IParseCommandRunner_0;

		// Token: 0x040008B4 RID: 2228
		private static readonly IntPtr NativeMethodInfoPtr_GetSessionAsync_Public_Virtual_Final_New_Task_1_IObjectState_String_CancellationToken_0;

		// Token: 0x040008B5 RID: 2229
		private static readonly IntPtr NativeMethodInfoPtr_RevokeAsync_Public_Virtual_Final_New_Task_String_CancellationToken_0;

		// Token: 0x040008B6 RID: 2230
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeToRevocableSessionAsync_Public_Virtual_Final_New_Task_1_IObjectState_String_CancellationToken_0;

		// Token: 0x040008B7 RID: 2231
		private static readonly IntPtr NativeMethodInfoPtr_IsRevocableSessionToken_Public_Virtual_Final_New_Boolean_String_0;

		// Token: 0x02000156 RID: 342
		[ObfuscatedName("Parse.Core.Internal.ParseSessionController/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique : Object
		{
			// Token: 0x06000CDB RID: 3291 RVA: 0x00043FF4 File Offset: 0x000421F4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseSessionController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseSessionController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000CDC RID: 3292 RVA: 0x00044040 File Offset: 0x00042240
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028441, XrefRangeEnd = 1028461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IObjectState _GetSessionAsync_b__2_0(Task<Tuple<HttpStatusCode, IDictionary<string, Object>>> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseSessionController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeMethodInfoPtr__GetSessionAsync_b__2_0_Internal_IObjectState_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IObjectState>(intPtr3) : null;
				}
			}

			// Token: 0x06000CDD RID: 3293 RVA: 0x000440B0 File Offset: 0x000422B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028461, XrefRangeEnd = 1028481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IObjectState _UpgradeToRevocableSessionAsync_b__4_0(Task<Tuple<HttpStatusCode, IDictionary<string, Object>>> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseSessionController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeMethodInfoPtr__UpgradeToRevocableSessionAsync_b__4_0_Internal_IObjectState_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IObjectState>(intPtr3) : null;
				}
			}

			// Token: 0x06000CDE RID: 3294 RVA: 0x00044120 File Offset: 0x00042320
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique()
			{
				Il2CppClassPointerStore<ParseSessionController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseSessionController>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseSessionController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique>.NativeClassPtr);
				ParseSessionController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseSessionController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique>.NativeClassPtr, "<>9");
				ParseSessionController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeFieldInfoPtr___9__2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseSessionController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique>.NativeClassPtr, "<>9__2_0");
				ParseSessionController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeFieldInfoPtr___9__4_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseSessionController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique>.NativeClassPtr, "<>9__4_0");
				ParseSessionController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseSessionController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique>.NativeClassPtr, 100664869);
				ParseSessionController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeMethodInfoPtr__GetSessionAsync_b__2_0_Internal_IObjectState_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseSessionController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique>.NativeClassPtr, 100664870);
				ParseSessionController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeMethodInfoPtr__UpgradeToRevocableSessionAsync_b__4_0_Internal_IObjectState_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseSessionController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique>.NativeClassPtr, 100664871);
			}

			// Token: 0x06000CDF RID: 3295 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000362 RID: 866
			// (get) Token: 0x06000CE0 RID: 3296 RVA: 0x000441C4 File Offset: 0x000423C4
			// (set) Token: 0x06000CE1 RID: 3297 RVA: 0x000441EF File Offset: 0x000423EF
			public unsafe static ParseSessionController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseSessionController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseSessionController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseSessionController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000363 RID: 867
			// (get) Token: 0x06000CE2 RID: 3298 RVA: 0x00044204 File Offset: 0x00042404
			// (set) Token: 0x06000CE3 RID: 3299 RVA: 0x0004422F File Offset: 0x0004242F
			public unsafe static Func<Task<Tuple<HttpStatusCode, IDictionary<string, Object>>>, IObjectState> __9__2_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseSessionController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeFieldInfoPtr___9__2_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<Tuple<HttpStatusCode, IDictionary<string, Object>>>, IObjectState>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseSessionController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeFieldInfoPtr___9__2_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000364 RID: 868
			// (get) Token: 0x06000CE4 RID: 3300 RVA: 0x00044244 File Offset: 0x00042444
			// (set) Token: 0x06000CE5 RID: 3301 RVA: 0x0004426F File Offset: 0x0004246F
			public unsafe static Func<Task<Tuple<HttpStatusCode, IDictionary<string, Object>>>, IObjectState> __9__4_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseSessionController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeFieldInfoPtr___9__4_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<Tuple<HttpStatusCode, IDictionary<string, Object>>>, IObjectState>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseSessionController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeFieldInfoPtr___9__4_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040008B8 RID: 2232
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040008B9 RID: 2233
			private static readonly IntPtr NativeFieldInfoPtr___9__2_0;

			// Token: 0x040008BA RID: 2234
			private static readonly IntPtr NativeFieldInfoPtr___9__4_0;

			// Token: 0x040008BB RID: 2235
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040008BC RID: 2236
			private static readonly IntPtr NativeMethodInfoPtr__GetSessionAsync_b__2_0_Internal_IObjectState_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_0;

			// Token: 0x040008BD RID: 2237
			private static readonly IntPtr NativeMethodInfoPtr__UpgradeToRevocableSessionAsync_b__4_0_Internal_IObjectState_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_0;
		}
	}
}

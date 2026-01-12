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
	// Token: 0x0200015E RID: 350
	public class ParseUserController : Object
	{
		// Token: 0x06000D37 RID: 3383 RVA: 0x00045C6C File Offset: 0x00043E6C
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseUserController(IParseCommandRunner commandRunner)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseUserController>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(commandRunner);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUserController.NativeMethodInfoPtr__ctor_Public_Void_IParseCommandRunner_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D38 RID: 3384 RVA: 0x00045CD0 File Offset: 0x00043ED0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1029138, XrefRangeEnd = 1029172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task<IObjectState> SignUpAsync(IObjectState state, IDictionary<string, IParseFieldOperation> operations, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(operations);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUserController.NativeMethodInfoPtr_SignUpAsync_Public_Virtual_Final_New_Task_1_IObjectState_IObjectState_IDictionary_2_String_IParseFieldOperation_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IObjectState>>(intPtr3) : null;
		}

		// Token: 0x06000D39 RID: 3385 RVA: 0x00045D74 File Offset: 0x00043F74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1029172, XrefRangeEnd = 1029222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task<IObjectState> LogInAsync(string username, string password, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(username);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(password);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUserController.NativeMethodInfoPtr_LogInAsync_Public_Virtual_Final_New_Task_1_IObjectState_String_String_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IObjectState>>(intPtr3) : null;
		}

		// Token: 0x06000D3A RID: 3386 RVA: 0x00045E18 File Offset: 0x00044018
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1029222, XrefRangeEnd = 1029270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task<IObjectState> LogInAsync(string authType, IDictionary<string, Object> data, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(authType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUserController.NativeMethodInfoPtr_LogInAsync_Public_Virtual_Final_New_Task_1_IObjectState_String_IDictionary_2_String_Object_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IObjectState>>(intPtr3) : null;
		}

		// Token: 0x06000D3B RID: 3387 RVA: 0x00045EBC File Offset: 0x000440BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1029270, XrefRangeEnd = 1029300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task<IObjectState> GetUserAsync(string sessionToken, CancellationToken cancellationToken)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUserController.NativeMethodInfoPtr_GetUserAsync_Public_Virtual_Final_New_Task_1_IObjectState_String_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IObjectState>>(intPtr3) : null;
		}

		// Token: 0x06000D3C RID: 3388 RVA: 0x00045F48 File Offset: 0x00044148
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1029300, XrefRangeEnd = 1029322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task RequestPasswordResetAsync(string email, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(email);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUserController.NativeMethodInfoPtr_RequestPasswordResetAsync_Public_Virtual_Final_New_Task_String_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000D3D RID: 3389 RVA: 0x00045FD4 File Offset: 0x000441D4
		// Note: this type is marked as 'beforefieldinit'.
		static ParseUserController()
		{
			Il2CppClassPointerStore<ParseUserController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "ParseUserController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseUserController>.NativeClassPtr);
			ParseUserController.NativeFieldInfoPtr_commandRunner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUserController>.NativeClassPtr, "commandRunner");
			ParseUserController.NativeMethodInfoPtr__ctor_Public_Void_IParseCommandRunner_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUserController>.NativeClassPtr, 100664908);
			ParseUserController.NativeMethodInfoPtr_SignUpAsync_Public_Virtual_Final_New_Task_1_IObjectState_IObjectState_IDictionary_2_String_IParseFieldOperation_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUserController>.NativeClassPtr, 100664909);
			ParseUserController.NativeMethodInfoPtr_LogInAsync_Public_Virtual_Final_New_Task_1_IObjectState_String_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUserController>.NativeClassPtr, 100664910);
			ParseUserController.NativeMethodInfoPtr_LogInAsync_Public_Virtual_Final_New_Task_1_IObjectState_String_IDictionary_2_String_Object_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUserController>.NativeClassPtr, 100664911);
			ParseUserController.NativeMethodInfoPtr_GetUserAsync_Public_Virtual_Final_New_Task_1_IObjectState_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUserController>.NativeClassPtr, 100664912);
			ParseUserController.NativeMethodInfoPtr_RequestPasswordResetAsync_Public_Virtual_Final_New_Task_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUserController>.NativeClassPtr, 100664913);
		}

		// Token: 0x06000D3E RID: 3390 RVA: 0x00002409 File Offset: 0x00000609
		public ParseUserController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x06000D3F RID: 3391 RVA: 0x00046090 File Offset: 0x00044290
		// (set) Token: 0x06000D40 RID: 3392 RVA: 0x000460C4 File Offset: 0x000442C4
		public unsafe IParseCommandRunner commandRunner
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUserController.NativeFieldInfoPtr_commandRunner);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IParseCommandRunner>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUserController.NativeFieldInfoPtr_commandRunner), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040008F1 RID: 2289
		private static readonly IntPtr NativeFieldInfoPtr_commandRunner;

		// Token: 0x040008F2 RID: 2290
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IParseCommandRunner_0;

		// Token: 0x040008F3 RID: 2291
		private static readonly IntPtr NativeMethodInfoPtr_SignUpAsync_Public_Virtual_Final_New_Task_1_IObjectState_IObjectState_IDictionary_2_String_IParseFieldOperation_CancellationToken_0;

		// Token: 0x040008F4 RID: 2292
		private static readonly IntPtr NativeMethodInfoPtr_LogInAsync_Public_Virtual_Final_New_Task_1_IObjectState_String_String_CancellationToken_0;

		// Token: 0x040008F5 RID: 2293
		private static readonly IntPtr NativeMethodInfoPtr_LogInAsync_Public_Virtual_Final_New_Task_1_IObjectState_String_IDictionary_2_String_Object_CancellationToken_0;

		// Token: 0x040008F6 RID: 2294
		private static readonly IntPtr NativeMethodInfoPtr_GetUserAsync_Public_Virtual_Final_New_Task_1_IObjectState_String_CancellationToken_0;

		// Token: 0x040008F7 RID: 2295
		private static readonly IntPtr NativeMethodInfoPtr_RequestPasswordResetAsync_Public_Virtual_Final_New_Task_String_CancellationToken_0;

		// Token: 0x0200015F RID: 351
		[ObfuscatedName("Parse.Core.Internal.ParseUserController/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique : Object
		{
			// Token: 0x06000D41 RID: 3393 RVA: 0x000460EC File Offset: 0x000442EC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000D42 RID: 3394 RVA: 0x00046138 File Offset: 0x00044338
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1029004, XrefRangeEnd = 1029042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IObjectState _SignUpAsync_b__2_0(Task<Tuple<HttpStatusCode, IDictionary<string, Object>>> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique.NativeMethodInfoPtr__SignUpAsync_b__2_0_Internal_IObjectState_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IObjectState>(intPtr3) : null;
				}
			}

			// Token: 0x06000D43 RID: 3395 RVA: 0x000461A8 File Offset: 0x000443A8
			[CallerCount(0)]
			public unsafe void _SignUpAsync_b__2_1(MutableObjectState mutableClone)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(mutableClone);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique.NativeMethodInfoPtr__SignUpAsync_b__2_1_Internal_Void_MutableObjectState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000D44 RID: 3396 RVA: 0x00046204 File Offset: 0x00044404
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1029042, XrefRangeEnd = 1029076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IObjectState _LogInAsync_b__3_0(Task<Tuple<HttpStatusCode, IDictionary<string, Object>>> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique.NativeMethodInfoPtr__LogInAsync_b__3_0_Internal_IObjectState_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IObjectState>(intPtr3) : null;
				}
			}

			// Token: 0x06000D45 RID: 3397 RVA: 0x00046274 File Offset: 0x00044474
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1029076, XrefRangeEnd = 1029110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IObjectState _LogInAsync_b__4_0(Task<Tuple<HttpStatusCode, IDictionary<string, Object>>> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique.NativeMethodInfoPtr__LogInAsync_b__4_0_Internal_IObjectState_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IObjectState>(intPtr3) : null;
				}
			}

			// Token: 0x06000D46 RID: 3398 RVA: 0x000462E4 File Offset: 0x000444E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1029110, XrefRangeEnd = 1029130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IObjectState _GetUserAsync_b__5_0(Task<Tuple<HttpStatusCode, IDictionary<string, Object>>> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique.NativeMethodInfoPtr__GetUserAsync_b__5_0_Internal_IObjectState_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IObjectState>(intPtr3) : null;
				}
			}

			// Token: 0x06000D47 RID: 3399 RVA: 0x00046354 File Offset: 0x00044554
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique()
			{
				Il2CppClassPointerStore<ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseUserController>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique>.NativeClassPtr);
				ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique>.NativeClassPtr, "<>9");
				ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique.NativeFieldInfoPtr___9__2_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique>.NativeClassPtr, "<>9__2_1");
				ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique.NativeFieldInfoPtr___9__2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique>.NativeClassPtr, "<>9__2_0");
				ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique.NativeFieldInfoPtr___9__3_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique>.NativeClassPtr, "<>9__3_0");
				ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique.NativeFieldInfoPtr___9__4_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique>.NativeClassPtr, "<>9__4_0");
				ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique.NativeFieldInfoPtr___9__5_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique>.NativeClassPtr, "<>9__5_0");
				ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique>.NativeClassPtr, 100664915);
				ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique.NativeMethodInfoPtr__SignUpAsync_b__2_0_Internal_IObjectState_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique>.NativeClassPtr, 100664916);
				ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique.NativeMethodInfoPtr__SignUpAsync_b__2_1_Internal_Void_MutableObjectState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique>.NativeClassPtr, 100664917);
				ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique.NativeMethodInfoPtr__LogInAsync_b__3_0_Internal_IObjectState_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique>.NativeClassPtr, 100664918);
				ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique.NativeMethodInfoPtr__LogInAsync_b__4_0_Internal_IObjectState_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique>.NativeClassPtr, 100664919);
				ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique.NativeMethodInfoPtr__GetUserAsync_b__5_0_Internal_IObjectState_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique>.NativeClassPtr, 100664920);
			}

			// Token: 0x06000D48 RID: 3400 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000377 RID: 887
			// (get) Token: 0x06000D49 RID: 3401 RVA: 0x00046470 File Offset: 0x00044670
			// (set) Token: 0x06000D4A RID: 3402 RVA: 0x0004649B File Offset: 0x0004469B
			public unsafe static ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000378 RID: 888
			// (get) Token: 0x06000D4B RID: 3403 RVA: 0x000464B0 File Offset: 0x000446B0
			// (set) Token: 0x06000D4C RID: 3404 RVA: 0x000464DB File Offset: 0x000446DB
			public unsafe static Action<MutableObjectState> __9__2_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique.NativeFieldInfoPtr___9__2_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MutableObjectState>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique.NativeFieldInfoPtr___9__2_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000379 RID: 889
			// (get) Token: 0x06000D4D RID: 3405 RVA: 0x000464F0 File Offset: 0x000446F0
			// (set) Token: 0x06000D4E RID: 3406 RVA: 0x0004651B File Offset: 0x0004471B
			public unsafe static Func<Task<Tuple<HttpStatusCode, IDictionary<string, Object>>>, IObjectState> __9__2_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique.NativeFieldInfoPtr___9__2_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<Tuple<HttpStatusCode, IDictionary<string, Object>>>, IObjectState>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique.NativeFieldInfoPtr___9__2_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700037A RID: 890
			// (get) Token: 0x06000D4F RID: 3407 RVA: 0x00046530 File Offset: 0x00044730
			// (set) Token: 0x06000D50 RID: 3408 RVA: 0x0004655B File Offset: 0x0004475B
			public unsafe static Func<Task<Tuple<HttpStatusCode, IDictionary<string, Object>>>, IObjectState> __9__3_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique.NativeFieldInfoPtr___9__3_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<Tuple<HttpStatusCode, IDictionary<string, Object>>>, IObjectState>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique.NativeFieldInfoPtr___9__3_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700037B RID: 891
			// (get) Token: 0x06000D51 RID: 3409 RVA: 0x00046570 File Offset: 0x00044770
			// (set) Token: 0x06000D52 RID: 3410 RVA: 0x0004659B File Offset: 0x0004479B
			public unsafe static Func<Task<Tuple<HttpStatusCode, IDictionary<string, Object>>>, IObjectState> __9__4_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique.NativeFieldInfoPtr___9__4_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<Tuple<HttpStatusCode, IDictionary<string, Object>>>, IObjectState>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique.NativeFieldInfoPtr___9__4_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700037C RID: 892
			// (get) Token: 0x06000D53 RID: 3411 RVA: 0x000465B0 File Offset: 0x000447B0
			// (set) Token: 0x06000D54 RID: 3412 RVA: 0x000465DB File Offset: 0x000447DB
			public unsafe static Func<Task<Tuple<HttpStatusCode, IDictionary<string, Object>>>, IObjectState> __9__5_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique.NativeFieldInfoPtr___9__5_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<Tuple<HttpStatusCode, IDictionary<string, Object>>>, IObjectState>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseUserController.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaTu1HtUnique.NativeFieldInfoPtr___9__5_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040008F8 RID: 2296
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040008F9 RID: 2297
			private static readonly IntPtr NativeFieldInfoPtr___9__2_1;

			// Token: 0x040008FA RID: 2298
			private static readonly IntPtr NativeFieldInfoPtr___9__2_0;

			// Token: 0x040008FB RID: 2299
			private static readonly IntPtr NativeFieldInfoPtr___9__3_0;

			// Token: 0x040008FC RID: 2300
			private static readonly IntPtr NativeFieldInfoPtr___9__4_0;

			// Token: 0x040008FD RID: 2301
			private static readonly IntPtr NativeFieldInfoPtr___9__5_0;

			// Token: 0x040008FE RID: 2302
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040008FF RID: 2303
			private static readonly IntPtr NativeMethodInfoPtr__SignUpAsync_b__2_0_Internal_IObjectState_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_0;

			// Token: 0x04000900 RID: 2304
			private static readonly IntPtr NativeMethodInfoPtr__SignUpAsync_b__2_1_Internal_Void_MutableObjectState_0;

			// Token: 0x04000901 RID: 2305
			private static readonly IntPtr NativeMethodInfoPtr__LogInAsync_b__3_0_Internal_IObjectState_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_0;

			// Token: 0x04000902 RID: 2306
			private static readonly IntPtr NativeMethodInfoPtr__LogInAsync_b__4_0_Internal_IObjectState_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_0;

			// Token: 0x04000903 RID: 2307
			private static readonly IntPtr NativeMethodInfoPtr__GetUserAsync_b__5_0_Internal_IObjectState_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_0;
		}

		// Token: 0x02000160 RID: 352
		[ObfuscatedName("Parse.Core.Internal.ParseUserController/<>c__DisplayClass3_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2Obt0 : Object
		{
			// Token: 0x06000D55 RID: 3413 RVA: 0x000465F0 File Offset: 0x000447F0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2Obt0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseUserController.ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2Obt0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUserController.ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2Obt0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000D56 RID: 3414 RVA: 0x0004663C File Offset: 0x0004483C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1029130, XrefRangeEnd = 1029134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _LogInAsync_b__1(MutableObjectState mutableClone)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(mutableClone);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUserController.ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2Obt0.NativeMethodInfoPtr__LogInAsync_b__1_Internal_Void_MutableObjectState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000D57 RID: 3415 RVA: 0x00046698 File Offset: 0x00044898
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2Obt0()
			{
				Il2CppClassPointerStore<ParseUserController.ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2Obt0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseUserController>.NativeClassPtr, "<>c__DisplayClass3_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseUserController.ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2Obt0>.NativeClassPtr);
				ParseUserController.ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2Obt0.NativeFieldInfoPtr_t = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUserController.ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2Obt0>.NativeClassPtr, "t");
				ParseUserController.ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2Obt0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUserController.ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2Obt0>.NativeClassPtr, 100664921);
				ParseUserController.ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2Obt0.NativeMethodInfoPtr__LogInAsync_b__1_Internal_Void_MutableObjectState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUserController.ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2Obt0>.NativeClassPtr, 100664922);
			}

			// Token: 0x06000D58 RID: 3416 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2Obt0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700037D RID: 893
			// (get) Token: 0x06000D59 RID: 3417 RVA: 0x00046700 File Offset: 0x00044900
			// (set) Token: 0x06000D5A RID: 3418 RVA: 0x00046734 File Offset: 0x00044934
			public unsafe Task<Tuple<HttpStatusCode, IDictionary<string, Object>>> t
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUserController.ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2Obt0.NativeFieldInfoPtr_t);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task<Tuple<HttpStatusCode, IDictionary<string, Object>>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUserController.ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2Obt0.NativeFieldInfoPtr_t), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000904 RID: 2308
			private static readonly IntPtr NativeFieldInfoPtr_t;

			// Token: 0x04000905 RID: 2309
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000906 RID: 2310
			private static readonly IntPtr NativeMethodInfoPtr__LogInAsync_b__1_Internal_Void_MutableObjectState_0;
		}

		// Token: 0x02000161 RID: 353
		[ObfuscatedName("Parse.Core.Internal.ParseUserController/<>c__DisplayClass4_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2Obt1 : Object
		{
			// Token: 0x06000D5B RID: 3419 RVA: 0x0004675C File Offset: 0x0004495C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2Obt1()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseUserController.ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2Obt1>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUserController.ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2Obt1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000D5C RID: 3420 RVA: 0x000467A8 File Offset: 0x000449A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1029134, XrefRangeEnd = 1029138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _LogInAsync_b__1(MutableObjectState mutableClone)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(mutableClone);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUserController.ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2Obt1.NativeMethodInfoPtr__LogInAsync_b__1_Internal_Void_MutableObjectState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000D5D RID: 3421 RVA: 0x00046804 File Offset: 0x00044A04
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2Obt1()
			{
				Il2CppClassPointerStore<ParseUserController.ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2Obt1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseUserController>.NativeClassPtr, "<>c__DisplayClass4_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseUserController.ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2Obt1>.NativeClassPtr);
				ParseUserController.ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2Obt1.NativeFieldInfoPtr_t = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUserController.ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2Obt1>.NativeClassPtr, "t");
				ParseUserController.ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2Obt1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUserController.ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2Obt1>.NativeClassPtr, 100664923);
				ParseUserController.ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2Obt1.NativeMethodInfoPtr__LogInAsync_b__1_Internal_Void_MutableObjectState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUserController.ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2Obt1>.NativeClassPtr, 100664924);
			}

			// Token: 0x06000D5E RID: 3422 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2Obt1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700037E RID: 894
			// (get) Token: 0x06000D5F RID: 3423 RVA: 0x0004686C File Offset: 0x00044A6C
			// (set) Token: 0x06000D60 RID: 3424 RVA: 0x000468A0 File Offset: 0x00044AA0
			public unsafe Task<Tuple<HttpStatusCode, IDictionary<string, Object>>> t
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUserController.ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2Obt1.NativeFieldInfoPtr_t);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task<Tuple<HttpStatusCode, IDictionary<string, Object>>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUserController.ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2Obt1.NativeFieldInfoPtr_t), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000907 RID: 2311
			private static readonly IntPtr NativeFieldInfoPtr_t;

			// Token: 0x04000908 RID: 2312
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000909 RID: 2313
			private static readonly IntPtr NativeMethodInfoPtr__LogInAsync_b__1_Internal_Void_MutableObjectState_0;
		}
	}
}

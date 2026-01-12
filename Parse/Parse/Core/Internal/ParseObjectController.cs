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
	// Token: 0x0200012D RID: 301
	public class ParseObjectController : Object
	{
		// Token: 0x06000AF3 RID: 2803 RVA: 0x00039614 File Offset: 0x00037814
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseObjectController(IParseCommandRunner commandRunner)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseObjectController>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(commandRunner);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObjectController.NativeMethodInfoPtr__ctor_Public_Void_IParseCommandRunner_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000AF4 RID: 2804 RVA: 0x00039678 File Offset: 0x00037878
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1026019, XrefRangeEnd = 1026062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task<IObjectState> FetchAsync(IObjectState state, string sessionToken, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(sessionToken);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObjectController.NativeMethodInfoPtr_FetchAsync_Public_Virtual_Final_New_Task_1_IObjectState_IObjectState_String_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IObjectState>>(intPtr3) : null;
		}

		// Token: 0x06000AF5 RID: 2805 RVA: 0x0003971C File Offset: 0x0003791C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1026062, XrefRangeEnd = 1026123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task<IObjectState> SaveAsync(IObjectState state, IDictionary<string, IParseFieldOperation> operations, string sessionToken, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(operations);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(sessionToken);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObjectController.NativeMethodInfoPtr_SaveAsync_Public_Virtual_Final_New_Task_1_IObjectState_IObjectState_IDictionary_2_String_IParseFieldOperation_String_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IObjectState>>(intPtr3) : null;
		}

		// Token: 0x06000AF6 RID: 2806 RVA: 0x000397D8 File Offset: 0x000379D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1026123, XrefRangeEnd = 1026188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IList<Task<IObjectState>> SaveAllAsync(IList<IObjectState> states, IList<IDictionary<string, IParseFieldOperation>> operationsList, string sessionToken, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(states);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(operationsList);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(sessionToken);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObjectController.NativeMethodInfoPtr_SaveAllAsync_Public_Virtual_Final_New_IList_1_Task_1_IObjectState_IList_1_IObjectState_IList_1_IDictionary_2_String_IParseFieldOperation_String_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<Task<IObjectState>>>(intPtr3) : null;
		}

		// Token: 0x06000AF7 RID: 2807 RVA: 0x00039894 File Offset: 0x00037A94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1026188, XrefRangeEnd = 1026207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task DeleteAsync(IObjectState state, string sessionToken, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(sessionToken);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObjectController.NativeMethodInfoPtr_DeleteAsync_Public_Virtual_Final_New_Task_IObjectState_String_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000AF8 RID: 2808 RVA: 0x00039938 File Offset: 0x00037B38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1026207, XrefRangeEnd = 1026253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IList<Task> DeleteAllAsync(IList<IObjectState> states, string sessionToken, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(states);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(sessionToken);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObjectController.NativeMethodInfoPtr_DeleteAllAsync_Public_Virtual_Final_New_IList_1_Task_IList_1_IObjectState_String_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<Task>>(intPtr3) : null;
		}

		// Token: 0x06000AF9 RID: 2809 RVA: 0x000399DC File Offset: 0x00037BDC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1026283, RefRangeEnd = 1026285, XrefRangeStart = 1026253, XrefRangeEnd = 1026283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IList<Task<IDictionary<string, Object>>> ExecuteBatchRequests(IList<ParseCommand> requests, string sessionToken, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(requests);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(sessionToken);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObjectController.NativeMethodInfoPtr_ExecuteBatchRequests_Internal_IList_1_Task_1_IDictionary_2_String_Object_IList_1_ParseCommand_String_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<Task<IDictionary<string, Object>>>>(intPtr3) : null;
		}

		// Token: 0x06000AFA RID: 2810 RVA: 0x00039A80 File Offset: 0x00037C80
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1026377, RefRangeEnd = 1026379, XrefRangeStart = 1026285, XrefRangeEnd = 1026377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IList<Task<IDictionary<string, Object>>> ExecuteBatchRequest(IList<ParseCommand> requests, string sessionToken, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(requests);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(sessionToken);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObjectController.NativeMethodInfoPtr_ExecuteBatchRequest_Private_IList_1_Task_1_IDictionary_2_String_Object_IList_1_ParseCommand_String_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<Task<IDictionary<string, Object>>>>(intPtr3) : null;
		}

		// Token: 0x06000AFB RID: 2811 RVA: 0x00039B24 File Offset: 0x00037D24
		// Note: this type is marked as 'beforefieldinit'.
		static ParseObjectController()
		{
			Il2CppClassPointerStore<ParseObjectController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "ParseObjectController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseObjectController>.NativeClassPtr);
			ParseObjectController.NativeFieldInfoPtr_commandRunner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObjectController>.NativeClassPtr, "commandRunner");
			ParseObjectController.NativeMethodInfoPtr__ctor_Public_Void_IParseCommandRunner_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObjectController>.NativeClassPtr, 100664607);
			ParseObjectController.NativeMethodInfoPtr_FetchAsync_Public_Virtual_Final_New_Task_1_IObjectState_IObjectState_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObjectController>.NativeClassPtr, 100664608);
			ParseObjectController.NativeMethodInfoPtr_SaveAsync_Public_Virtual_Final_New_Task_1_IObjectState_IObjectState_IDictionary_2_String_IParseFieldOperation_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObjectController>.NativeClassPtr, 100664609);
			ParseObjectController.NativeMethodInfoPtr_SaveAllAsync_Public_Virtual_Final_New_IList_1_Task_1_IObjectState_IList_1_IObjectState_IList_1_IDictionary_2_String_IParseFieldOperation_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObjectController>.NativeClassPtr, 100664610);
			ParseObjectController.NativeMethodInfoPtr_DeleteAsync_Public_Virtual_Final_New_Task_IObjectState_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObjectController>.NativeClassPtr, 100664611);
			ParseObjectController.NativeMethodInfoPtr_DeleteAllAsync_Public_Virtual_Final_New_IList_1_Task_IList_1_IObjectState_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObjectController>.NativeClassPtr, 100664612);
			ParseObjectController.NativeMethodInfoPtr_ExecuteBatchRequests_Internal_IList_1_Task_1_IDictionary_2_String_Object_IList_1_ParseCommand_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObjectController>.NativeClassPtr, 100664613);
			ParseObjectController.NativeMethodInfoPtr_ExecuteBatchRequest_Private_IList_1_Task_1_IDictionary_2_String_Object_IList_1_ParseCommand_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObjectController>.NativeClassPtr, 100664614);
		}

		// Token: 0x06000AFC RID: 2812 RVA: 0x00002409 File Offset: 0x00000609
		public ParseObjectController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000AFD RID: 2813 RVA: 0x00039C08 File Offset: 0x00037E08
		// (set) Token: 0x06000AFE RID: 2814 RVA: 0x00039C3C File Offset: 0x00037E3C
		public unsafe IParseCommandRunner commandRunner
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObjectController.NativeFieldInfoPtr_commandRunner);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IParseCommandRunner>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObjectController.NativeFieldInfoPtr_commandRunner), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000768 RID: 1896
		private static readonly IntPtr NativeFieldInfoPtr_commandRunner;

		// Token: 0x04000769 RID: 1897
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IParseCommandRunner_0;

		// Token: 0x0400076A RID: 1898
		private static readonly IntPtr NativeMethodInfoPtr_FetchAsync_Public_Virtual_Final_New_Task_1_IObjectState_IObjectState_String_CancellationToken_0;

		// Token: 0x0400076B RID: 1899
		private static readonly IntPtr NativeMethodInfoPtr_SaveAsync_Public_Virtual_Final_New_Task_1_IObjectState_IObjectState_IDictionary_2_String_IParseFieldOperation_String_CancellationToken_0;

		// Token: 0x0400076C RID: 1900
		private static readonly IntPtr NativeMethodInfoPtr_SaveAllAsync_Public_Virtual_Final_New_IList_1_Task_1_IObjectState_IList_1_IObjectState_IList_1_IDictionary_2_String_IParseFieldOperation_String_CancellationToken_0;

		// Token: 0x0400076D RID: 1901
		private static readonly IntPtr NativeMethodInfoPtr_DeleteAsync_Public_Virtual_Final_New_Task_IObjectState_String_CancellationToken_0;

		// Token: 0x0400076E RID: 1902
		private static readonly IntPtr NativeMethodInfoPtr_DeleteAllAsync_Public_Virtual_Final_New_IList_1_Task_IList_1_IObjectState_String_CancellationToken_0;

		// Token: 0x0400076F RID: 1903
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteBatchRequests_Internal_IList_1_Task_1_IDictionary_2_String_Object_IList_1_ParseCommand_String_CancellationToken_0;

		// Token: 0x04000770 RID: 1904
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteBatchRequest_Private_IList_1_Task_1_IDictionary_2_String_Object_IList_1_ParseCommand_String_CancellationToken_0;

		// Token: 0x0200012E RID: 302
		[ObfuscatedName("Parse.Core.Internal.ParseObjectController/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique : Object
		{
			// Token: 0x06000AFF RID: 2815 RVA: 0x00039C64 File Offset: 0x00037E64
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B00 RID: 2816 RVA: 0x00039CB0 File Offset: 0x00037EB0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1025708, XrefRangeEnd = 1025728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IObjectState _FetchAsync_b__2_0(Task<Tuple<HttpStatusCode, IDictionary<string, Object>>> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeMethodInfoPtr__FetchAsync_b__2_0_Internal_IObjectState_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IObjectState>(intPtr3) : null;
				}
			}

			// Token: 0x06000B01 RID: 2817 RVA: 0x00039D20 File Offset: 0x00037F20
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1025728, XrefRangeEnd = 1025763, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IObjectState _SaveAsync_b__3_0(Task<Tuple<HttpStatusCode, IDictionary<string, Object>>> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeMethodInfoPtr__SaveAsync_b__3_0_Internal_IObjectState_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IObjectState>(intPtr3) : null;
				}
			}

			// Token: 0x06000B02 RID: 2818 RVA: 0x00039D90 File Offset: 0x00037F90
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1025763, XrefRangeEnd = 1025803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ParseCommand _SaveAllAsync_b__4_0(IObjectState item, IDictionary<string, IParseFieldOperation> ops)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ops);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeMethodInfoPtr__SaveAllAsync_b__4_0_Internal_ParseCommand_IObjectState_IDictionary_2_String_IParseFieldOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseCommand>(intPtr3) : null;
			}

			// Token: 0x06000B03 RID: 2819 RVA: 0x00039E18 File Offset: 0x00038018
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1025803, XrefRangeEnd = 1025822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IObjectState _SaveAllAsync_b__4_1(Task<IDictionary<string, Object>> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeMethodInfoPtr__SaveAllAsync_b__4_1_Internal_IObjectState_Task_1_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IObjectState>(intPtr3) : null;
				}
			}

			// Token: 0x06000B04 RID: 2820 RVA: 0x00039E88 File Offset: 0x00038088
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1025822, XrefRangeEnd = 1025825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _DeleteAllAsync_b__6_0(IObjectState item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeMethodInfoPtr__DeleteAllAsync_b__6_0_Internal_Boolean_IObjectState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000B05 RID: 2821 RVA: 0x00039EF0 File Offset: 0x000380F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1025825, XrefRangeEnd = 1025846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ParseCommand _DeleteAllAsync_b__6_1(IObjectState item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeMethodInfoPtr__DeleteAllAsync_b__6_1_Internal_ParseCommand_IObjectState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseCommand>(intPtr3) : null;
				}
			}

			// Token: 0x06000B06 RID: 2822 RVA: 0x00039F60 File Offset: 0x00038160
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1025846, XrefRangeEnd = 1025867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Dictionary<string, Object> _ExecuteBatchRequest_b__9_0(ParseCommand r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeMethodInfoPtr__ExecuteBatchRequest_b__9_0_Internal_Dictionary_2_String_Object_ParseCommand_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
				}
			}

			// Token: 0x06000B07 RID: 2823 RVA: 0x00039FD0 File Offset: 0x000381D0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique()
			{
				Il2CppClassPointerStore<ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseObjectController>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique>.NativeClassPtr);
				ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique>.NativeClassPtr, "<>9");
				ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeFieldInfoPtr___9__2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique>.NativeClassPtr, "<>9__2_0");
				ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeFieldInfoPtr___9__3_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique>.NativeClassPtr, "<>9__3_0");
				ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeFieldInfoPtr___9__4_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique>.NativeClassPtr, "<>9__4_0");
				ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeFieldInfoPtr___9__4_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique>.NativeClassPtr, "<>9__4_1");
				ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeFieldInfoPtr___9__6_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique>.NativeClassPtr, "<>9__6_0");
				ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeFieldInfoPtr___9__6_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique>.NativeClassPtr, "<>9__6_1");
				ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeFieldInfoPtr___9__9_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique>.NativeClassPtr, "<>9__9_0");
				ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique>.NativeClassPtr, 100664616);
				ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeMethodInfoPtr__FetchAsync_b__2_0_Internal_IObjectState_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique>.NativeClassPtr, 100664617);
				ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeMethodInfoPtr__SaveAsync_b__3_0_Internal_IObjectState_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique>.NativeClassPtr, 100664618);
				ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeMethodInfoPtr__SaveAllAsync_b__4_0_Internal_ParseCommand_IObjectState_IDictionary_2_String_IParseFieldOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique>.NativeClassPtr, 100664619);
				ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeMethodInfoPtr__SaveAllAsync_b__4_1_Internal_IObjectState_Task_1_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique>.NativeClassPtr, 100664620);
				ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeMethodInfoPtr__DeleteAllAsync_b__6_0_Internal_Boolean_IObjectState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique>.NativeClassPtr, 100664621);
				ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeMethodInfoPtr__DeleteAllAsync_b__6_1_Internal_ParseCommand_IObjectState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique>.NativeClassPtr, 100664622);
				ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeMethodInfoPtr__ExecuteBatchRequest_b__9_0_Internal_Dictionary_2_String_Object_ParseCommand_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique>.NativeClassPtr, 100664623);
			}

			// Token: 0x06000B08 RID: 2824 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002EA RID: 746
			// (get) Token: 0x06000B09 RID: 2825 RVA: 0x0003A13C File Offset: 0x0003833C
			// (set) Token: 0x06000B0A RID: 2826 RVA: 0x0003A167 File Offset: 0x00038367
			public unsafe static ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002EB RID: 747
			// (get) Token: 0x06000B0B RID: 2827 RVA: 0x0003A17C File Offset: 0x0003837C
			// (set) Token: 0x06000B0C RID: 2828 RVA: 0x0003A1A7 File Offset: 0x000383A7
			public unsafe static Func<Task<Tuple<HttpStatusCode, IDictionary<string, Object>>>, IObjectState> __9__2_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeFieldInfoPtr___9__2_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<Tuple<HttpStatusCode, IDictionary<string, Object>>>, IObjectState>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeFieldInfoPtr___9__2_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002EC RID: 748
			// (get) Token: 0x06000B0D RID: 2829 RVA: 0x0003A1BC File Offset: 0x000383BC
			// (set) Token: 0x06000B0E RID: 2830 RVA: 0x0003A1E7 File Offset: 0x000383E7
			public unsafe static Func<Task<Tuple<HttpStatusCode, IDictionary<string, Object>>>, IObjectState> __9__3_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeFieldInfoPtr___9__3_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<Tuple<HttpStatusCode, IDictionary<string, Object>>>, IObjectState>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeFieldInfoPtr___9__3_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002ED RID: 749
			// (get) Token: 0x06000B0F RID: 2831 RVA: 0x0003A1FC File Offset: 0x000383FC
			// (set) Token: 0x06000B10 RID: 2832 RVA: 0x0003A227 File Offset: 0x00038427
			public unsafe static Func<IObjectState, IDictionary<string, IParseFieldOperation>, ParseCommand> __9__4_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeFieldInfoPtr___9__4_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IObjectState, IDictionary<string, IParseFieldOperation>, ParseCommand>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeFieldInfoPtr___9__4_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002EE RID: 750
			// (get) Token: 0x06000B11 RID: 2833 RVA: 0x0003A23C File Offset: 0x0003843C
			// (set) Token: 0x06000B12 RID: 2834 RVA: 0x0003A267 File Offset: 0x00038467
			public unsafe static Func<Task<IDictionary<string, Object>>, IObjectState> __9__4_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeFieldInfoPtr___9__4_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<IDictionary<string, Object>>, IObjectState>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeFieldInfoPtr___9__4_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002EF RID: 751
			// (get) Token: 0x06000B13 RID: 2835 RVA: 0x0003A27C File Offset: 0x0003847C
			// (set) Token: 0x06000B14 RID: 2836 RVA: 0x0003A2A7 File Offset: 0x000384A7
			public unsafe static Func<IObjectState, bool> __9__6_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeFieldInfoPtr___9__6_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IObjectState, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeFieldInfoPtr___9__6_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002F0 RID: 752
			// (get) Token: 0x06000B15 RID: 2837 RVA: 0x0003A2BC File Offset: 0x000384BC
			// (set) Token: 0x06000B16 RID: 2838 RVA: 0x0003A2E7 File Offset: 0x000384E7
			public unsafe static Func<IObjectState, ParseCommand> __9__6_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeFieldInfoPtr___9__6_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IObjectState, ParseCommand>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeFieldInfoPtr___9__6_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002F1 RID: 753
			// (get) Token: 0x06000B17 RID: 2839 RVA: 0x0003A2FC File Offset: 0x000384FC
			// (set) Token: 0x06000B18 RID: 2840 RVA: 0x0003A327 File Offset: 0x00038527
			public unsafe static Func<ParseCommand, Dictionary<string, Object>> __9__9_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeFieldInfoPtr___9__9_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ParseCommand, Dictionary<string, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseObjectController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1TuHt2IDStUnique.NativeFieldInfoPtr___9__9_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000771 RID: 1905
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000772 RID: 1906
			private static readonly IntPtr NativeFieldInfoPtr___9__2_0;

			// Token: 0x04000773 RID: 1907
			private static readonly IntPtr NativeFieldInfoPtr___9__3_0;

			// Token: 0x04000774 RID: 1908
			private static readonly IntPtr NativeFieldInfoPtr___9__4_0;

			// Token: 0x04000775 RID: 1909
			private static readonly IntPtr NativeFieldInfoPtr___9__4_1;

			// Token: 0x04000776 RID: 1910
			private static readonly IntPtr NativeFieldInfoPtr___9__6_0;

			// Token: 0x04000777 RID: 1911
			private static readonly IntPtr NativeFieldInfoPtr___9__6_1;

			// Token: 0x04000778 RID: 1912
			private static readonly IntPtr NativeFieldInfoPtr___9__9_0;

			// Token: 0x04000779 RID: 1913
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400077A RID: 1914
			private static readonly IntPtr NativeMethodInfoPtr__FetchAsync_b__2_0_Internal_IObjectState_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_0;

			// Token: 0x0400077B RID: 1915
			private static readonly IntPtr NativeMethodInfoPtr__SaveAsync_b__3_0_Internal_IObjectState_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_0;

			// Token: 0x0400077C RID: 1916
			private static readonly IntPtr NativeMethodInfoPtr__SaveAllAsync_b__4_0_Internal_ParseCommand_IObjectState_IDictionary_2_String_IParseFieldOperation_0;

			// Token: 0x0400077D RID: 1917
			private static readonly IntPtr NativeMethodInfoPtr__SaveAllAsync_b__4_1_Internal_IObjectState_Task_1_IDictionary_2_String_Object_0;

			// Token: 0x0400077E RID: 1918
			private static readonly IntPtr NativeMethodInfoPtr__DeleteAllAsync_b__6_0_Internal_Boolean_IObjectState_0;

			// Token: 0x0400077F RID: 1919
			private static readonly IntPtr NativeMethodInfoPtr__DeleteAllAsync_b__6_1_Internal_ParseCommand_IObjectState_0;

			// Token: 0x04000780 RID: 1920
			private static readonly IntPtr NativeMethodInfoPtr__ExecuteBatchRequest_b__9_0_Internal_Dictionary_2_String_Object_ParseCommand_0;
		}

		// Token: 0x0200012F RID: 303
		[ObfuscatedName("Parse.Core.Internal.ParseObjectController/<>c__DisplayClass3_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2ObtUnique : Object
		{
			// Token: 0x06000B19 RID: 2841 RVA: 0x0003A33C File Offset: 0x0003853C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2ObtUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseObjectController.ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2ObtUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObjectController.ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2ObtUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B1A RID: 2842 RVA: 0x0003A388 File Offset: 0x00038588
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1025867, XrefRangeEnd = 1025871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _SaveAsync_b__1(MutableObjectState mutableClone)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(mutableClone);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObjectController.ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2ObtUnique.NativeMethodInfoPtr__SaveAsync_b__1_Internal_Void_MutableObjectState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000B1B RID: 2843 RVA: 0x0003A3E4 File Offset: 0x000385E4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2ObtUnique()
			{
				Il2CppClassPointerStore<ParseObjectController.ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2ObtUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseObjectController>.NativeClassPtr, "<>c__DisplayClass3_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseObjectController.ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2ObtUnique>.NativeClassPtr);
				ParseObjectController.ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2ObtUnique.NativeFieldInfoPtr_t = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObjectController.ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2ObtUnique>.NativeClassPtr, "t");
				ParseObjectController.ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2ObtUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObjectController.ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2ObtUnique>.NativeClassPtr, 100664624);
				ParseObjectController.ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2ObtUnique.NativeMethodInfoPtr__SaveAsync_b__1_Internal_Void_MutableObjectState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObjectController.ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2ObtUnique>.NativeClassPtr, 100664625);
			}

			// Token: 0x06000B1C RID: 2844 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2ObtUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002F2 RID: 754
			// (get) Token: 0x06000B1D RID: 2845 RVA: 0x0003A44C File Offset: 0x0003864C
			// (set) Token: 0x06000B1E RID: 2846 RVA: 0x0003A480 File Offset: 0x00038680
			public unsafe Task<Tuple<HttpStatusCode, IDictionary<string, Object>>> t
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObjectController.ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2ObtUnique.NativeFieldInfoPtr_t);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task<Tuple<HttpStatusCode, IDictionary<string, Object>>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObjectController.ObjectCompilerGeneratedNPrivateSealedTa1Tu2HtIDSt2ObtUnique.NativeFieldInfoPtr_t), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000781 RID: 1921
			private static readonly IntPtr NativeFieldInfoPtr_t;

			// Token: 0x04000782 RID: 1922
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000783 RID: 1923
			private static readonly IntPtr NativeMethodInfoPtr__SaveAsync_b__1_Internal_Void_MutableObjectState_0;
		}

		// Token: 0x02000130 RID: 304
		[ObfuscatedName("Parse.Core.Internal.ParseObjectController/<>c__DisplayClass9_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedLi1TaID12StObtcInUnique : Object
		{
			// Token: 0x06000B1F RID: 2847 RVA: 0x0003A4A8 File Offset: 0x000386A8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedLi1TaID12StObtcInUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseObjectController.ObjectCompilerGeneratedNPrivateSealedLi1TaID12StObtcInUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObjectController.ObjectCompilerGeneratedNPrivateSealedLi1TaID12StObtcInUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B20 RID: 2848 RVA: 0x0003A4F4 File Offset: 0x000386F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1025871, XrefRangeEnd = 1026019, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _ExecuteBatchRequest_b__1(Task<Tuple<HttpStatusCode, IDictionary<string, Object>>> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObjectController.ObjectCompilerGeneratedNPrivateSealedLi1TaID12StObtcInUnique.NativeMethodInfoPtr__ExecuteBatchRequest_b__1_Internal_Void_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000B21 RID: 2849 RVA: 0x0003A550 File Offset: 0x00038750
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedLi1TaID12StObtcInUnique()
			{
				Il2CppClassPointerStore<ParseObjectController.ObjectCompilerGeneratedNPrivateSealedLi1TaID12StObtcInUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseObjectController>.NativeClassPtr, "<>c__DisplayClass9_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseObjectController.ObjectCompilerGeneratedNPrivateSealedLi1TaID12StObtcInUnique>.NativeClassPtr);
				ParseObjectController.ObjectCompilerGeneratedNPrivateSealedLi1TaID12StObtcInUnique.NativeFieldInfoPtr_tcss = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObjectController.ObjectCompilerGeneratedNPrivateSealedLi1TaID12StObtcInUnique>.NativeClassPtr, "tcss");
				ParseObjectController.ObjectCompilerGeneratedNPrivateSealedLi1TaID12StObtcInUnique.NativeFieldInfoPtr_batchSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseObjectController.ObjectCompilerGeneratedNPrivateSealedLi1TaID12StObtcInUnique>.NativeClassPtr, "batchSize");
				ParseObjectController.ObjectCompilerGeneratedNPrivateSealedLi1TaID12StObtcInUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObjectController.ObjectCompilerGeneratedNPrivateSealedLi1TaID12StObtcInUnique>.NativeClassPtr, 100664626);
				ParseObjectController.ObjectCompilerGeneratedNPrivateSealedLi1TaID12StObtcInUnique.NativeMethodInfoPtr__ExecuteBatchRequest_b__1_Internal_Void_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObjectController.ObjectCompilerGeneratedNPrivateSealedLi1TaID12StObtcInUnique>.NativeClassPtr, 100664627);
			}

			// Token: 0x06000B22 RID: 2850 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedLi1TaID12StObtcInUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002F3 RID: 755
			// (get) Token: 0x06000B23 RID: 2851 RVA: 0x0003A5CC File Offset: 0x000387CC
			// (set) Token: 0x06000B24 RID: 2852 RVA: 0x0003A600 File Offset: 0x00038800
			public unsafe List<TaskCompletionSource<IDictionary<string, Object>>> tcss
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObjectController.ObjectCompilerGeneratedNPrivateSealedLi1TaID12StObtcInUnique.NativeFieldInfoPtr_tcss);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TaskCompletionSource<IDictionary<string, Object>>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObjectController.ObjectCompilerGeneratedNPrivateSealedLi1TaID12StObtcInUnique.NativeFieldInfoPtr_tcss), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002F4 RID: 756
			// (get) Token: 0x06000B25 RID: 2853 RVA: 0x0003A628 File Offset: 0x00038828
			// (set) Token: 0x06000B26 RID: 2854 RVA: 0x0003A650 File Offset: 0x00038850
			public unsafe int batchSize
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObjectController.ObjectCompilerGeneratedNPrivateSealedLi1TaID12StObtcInUnique.NativeFieldInfoPtr_batchSize);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseObjectController.ObjectCompilerGeneratedNPrivateSealedLi1TaID12StObtcInUnique.NativeFieldInfoPtr_batchSize)) = value;
				}
			}

			// Token: 0x04000784 RID: 1924
			private static readonly IntPtr NativeFieldInfoPtr_tcss;

			// Token: 0x04000785 RID: 1925
			private static readonly IntPtr NativeFieldInfoPtr_batchSize;

			// Token: 0x04000786 RID: 1926
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000787 RID: 1927
			private static readonly IntPtr NativeMethodInfoPtr__ExecuteBatchRequest_b__1_Internal_Void_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_0;
		}
	}
}

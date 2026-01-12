using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Net;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;
using Parse.Core.Internal;

namespace Parse.Push.Internal
{
	// Token: 0x020000C1 RID: 193
	public class ParsePushController : Object
	{
		// Token: 0x060006E0 RID: 1760 RVA: 0x00025690 File Offset: 0x00023890
		[CallerCount(45)]
		[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParsePushController(IParseCommandRunner commandRunner, IParseCurrentUserController currentUserController)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParsePushController>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(commandRunner);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(currentUserController);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePushController.NativeMethodInfoPtr__ctor_Public_Void_IParseCommandRunner_IParseCurrentUserController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x0002570C File Offset: 0x0002390C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019399, XrefRangeEnd = 1019432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task SendPushNotificationAsync(IPushState state, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePushController.NativeMethodInfoPtr_SendPushNotificationAsync_Public_Virtual_Final_New_Task_IPushState_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x00025798 File Offset: 0x00023998
		// Note: this type is marked as 'beforefieldinit'.
		static ParsePushController()
		{
			Il2CppClassPointerStore<ParsePushController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Push.Internal", "ParsePushController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParsePushController>.NativeClassPtr);
			ParsePushController.NativeFieldInfoPtr_commandRunner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParsePushController>.NativeClassPtr, "commandRunner");
			ParsePushController.NativeFieldInfoPtr_currentUserController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParsePushController>.NativeClassPtr, "currentUserController");
			ParsePushController.NativeMethodInfoPtr__ctor_Public_Void_IParseCommandRunner_IParseCurrentUserController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePushController>.NativeClassPtr, 100664143);
			ParsePushController.NativeMethodInfoPtr_SendPushNotificationAsync_Public_Virtual_Final_New_Task_IPushState_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePushController>.NativeClassPtr, 100664144);
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x00002409 File Offset: 0x00000609
		public ParsePushController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x060006E4 RID: 1764 RVA: 0x00025818 File Offset: 0x00023A18
		// (set) Token: 0x060006E5 RID: 1765 RVA: 0x0002584C File Offset: 0x00023A4C
		public unsafe IParseCommandRunner commandRunner
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePushController.NativeFieldInfoPtr_commandRunner);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IParseCommandRunner>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePushController.NativeFieldInfoPtr_commandRunner), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x060006E6 RID: 1766 RVA: 0x00025874 File Offset: 0x00023A74
		// (set) Token: 0x060006E7 RID: 1767 RVA: 0x000258A8 File Offset: 0x00023AA8
		public unsafe IParseCurrentUserController currentUserController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePushController.NativeFieldInfoPtr_currentUserController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IParseCurrentUserController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePushController.NativeFieldInfoPtr_currentUserController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040004DE RID: 1246
		private static readonly IntPtr NativeFieldInfoPtr_commandRunner;

		// Token: 0x040004DF RID: 1247
		private static readonly IntPtr NativeFieldInfoPtr_currentUserController;

		// Token: 0x040004E0 RID: 1248
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IParseCommandRunner_IParseCurrentUserController_0;

		// Token: 0x040004E1 RID: 1249
		private static readonly IntPtr NativeMethodInfoPtr_SendPushNotificationAsync_Public_Virtual_Final_New_Task_IPushState_CancellationToken_0;

		// Token: 0x020000C2 RID: 194
		[ObfuscatedName("Parse.Push.Internal.ParsePushController/<>c__DisplayClass3_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedIPstPaCacaUnique : Object
		{
			// Token: 0x060006E8 RID: 1768 RVA: 0x000258D0 File Offset: 0x00023AD0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedIPstPaCacaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParsePushController.ObjectCompilerGeneratedNPrivateSealedIPstPaCacaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePushController.ObjectCompilerGeneratedNPrivateSealedIPstPaCacaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006E9 RID: 1769 RVA: 0x0002591C File Offset: 0x00023B1C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019374, XrefRangeEnd = 1019399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<Tuple<HttpStatusCode, IDictionary<string, Object>>> _SendPushNotificationAsync_b__0(Task<string> sessionTokenTask)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(sessionTokenTask);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePushController.ObjectCompilerGeneratedNPrivateSealedIPstPaCacaUnique.NativeMethodInfoPtr__SendPushNotificationAsync_b__0_Internal_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_Task_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Tuple<HttpStatusCode, IDictionary<string, Object>>>>(intPtr3) : null;
				}
			}

			// Token: 0x060006EA RID: 1770 RVA: 0x0002598C File Offset: 0x00023B8C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedIPstPaCacaUnique()
			{
				Il2CppClassPointerStore<ParsePushController.ObjectCompilerGeneratedNPrivateSealedIPstPaCacaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParsePushController>.NativeClassPtr, "<>c__DisplayClass3_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParsePushController.ObjectCompilerGeneratedNPrivateSealedIPstPaCacaUnique>.NativeClassPtr);
				ParsePushController.ObjectCompilerGeneratedNPrivateSealedIPstPaCacaUnique.NativeFieldInfoPtr_state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParsePushController.ObjectCompilerGeneratedNPrivateSealedIPstPaCacaUnique>.NativeClassPtr, "state");
				ParsePushController.ObjectCompilerGeneratedNPrivateSealedIPstPaCacaUnique.NativeFieldInfoPtr_field_Public_ParsePushController_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParsePushController.ObjectCompilerGeneratedNPrivateSealedIPstPaCacaUnique>.NativeClassPtr, "<>4__this");
				ParsePushController.ObjectCompilerGeneratedNPrivateSealedIPstPaCacaUnique.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParsePushController.ObjectCompilerGeneratedNPrivateSealedIPstPaCacaUnique>.NativeClassPtr, "cancellationToken");
				ParsePushController.ObjectCompilerGeneratedNPrivateSealedIPstPaCacaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePushController.ObjectCompilerGeneratedNPrivateSealedIPstPaCacaUnique>.NativeClassPtr, 100664145);
				ParsePushController.ObjectCompilerGeneratedNPrivateSealedIPstPaCacaUnique.NativeMethodInfoPtr__SendPushNotificationAsync_b__0_Internal_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_Task_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePushController.ObjectCompilerGeneratedNPrivateSealedIPstPaCacaUnique>.NativeClassPtr, 100664146);
			}

			// Token: 0x060006EB RID: 1771 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedIPstPaCacaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001C7 RID: 455
			// (get) Token: 0x060006EC RID: 1772 RVA: 0x00025A1C File Offset: 0x00023C1C
			// (set) Token: 0x060006ED RID: 1773 RVA: 0x00025A50 File Offset: 0x00023C50
			public unsafe IPushState state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePushController.ObjectCompilerGeneratedNPrivateSealedIPstPaCacaUnique.NativeFieldInfoPtr_state);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IPushState>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePushController.ObjectCompilerGeneratedNPrivateSealedIPstPaCacaUnique.NativeFieldInfoPtr_state), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001C8 RID: 456
			// (get) Token: 0x060006EE RID: 1774 RVA: 0x00025A78 File Offset: 0x00023C78
			// (set) Token: 0x060006EF RID: 1775 RVA: 0x00025AAC File Offset: 0x00023CAC
			public unsafe ParsePushController field_Public_ParsePushController_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePushController.ObjectCompilerGeneratedNPrivateSealedIPstPaCacaUnique.NativeFieldInfoPtr_field_Public_ParsePushController_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParsePushController>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePushController.ObjectCompilerGeneratedNPrivateSealedIPstPaCacaUnique.NativeFieldInfoPtr_field_Public_ParsePushController_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001C9 RID: 457
			// (get) Token: 0x060006F0 RID: 1776 RVA: 0x00025AD4 File Offset: 0x00023CD4
			// (set) Token: 0x060006F1 RID: 1777 RVA: 0x00025B06 File Offset: 0x00023D06
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePushController.ObjectCompilerGeneratedNPrivateSealedIPstPaCacaUnique.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePushController.ObjectCompilerGeneratedNPrivateSealedIPstPaCacaUnique.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x040004E2 RID: 1250
			private static readonly IntPtr NativeFieldInfoPtr_state;

			// Token: 0x040004E3 RID: 1251
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ParsePushController_0;

			// Token: 0x040004E4 RID: 1252
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x040004E5 RID: 1253
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040004E6 RID: 1254
			private static readonly IntPtr NativeMethodInfoPtr__SendPushNotificationAsync_b__0_Internal_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_Task_1_String_0;
		}
	}
}

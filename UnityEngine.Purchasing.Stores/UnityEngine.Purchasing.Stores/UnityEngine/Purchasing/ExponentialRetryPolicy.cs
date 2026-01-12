using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;

namespace UnityEngine.Purchasing
{
	// Token: 0x020000C0 RID: 192
	public class ExponentialRetryPolicy : Object
	{
		// Token: 0x06000757 RID: 1879 RVA: 0x00022848 File Offset: 0x00020A48
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 694237, RefRangeEnd = 694245, XrefRangeStart = 694237, XrefRangeEnd = 694245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExponentialRetryPolicy(int baseRetryDelay = 1000, int maxRetryDelay = 30000, int exponentialFactor = 2)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExponentialRetryPolicy>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref baseRetryDelay;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxRetryDelay;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref exponentialFactor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExponentialRetryPolicy.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x000228CC File Offset: 0x00020ACC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069152, XrefRangeEnd = 1069166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Invoke(Action<Action> actionToTry, Action onRetryAction)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(actionToTry);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onRetryAction);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExponentialRetryPolicy.NativeMethodInfoPtr_Invoke_Public_Virtual_Final_New_Void_Action_1_Action_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x00022940 File Offset: 0x00020B40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069166, XrefRangeEnd = 1069170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int AdjustDelay(int delay)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref delay;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExponentialRetryPolicy.NativeMethodInfoPtr_AdjustDelay_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x000229A4 File Offset: 0x00020BA4
		// Note: this type is marked as 'beforefieldinit'.
		static ExponentialRetryPolicy()
		{
			Il2CppClassPointerStore<ExponentialRetryPolicy>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "ExponentialRetryPolicy");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExponentialRetryPolicy>.NativeClassPtr);
			ExponentialRetryPolicy.NativeFieldInfoPtr_m_BaseRetryDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExponentialRetryPolicy>.NativeClassPtr, "m_BaseRetryDelay");
			ExponentialRetryPolicy.NativeFieldInfoPtr_m_MaxRetryDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExponentialRetryPolicy>.NativeClassPtr, "m_MaxRetryDelay");
			ExponentialRetryPolicy.NativeFieldInfoPtr_m_ExponentialFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExponentialRetryPolicy>.NativeClassPtr, "m_ExponentialFactor");
			ExponentialRetryPolicy.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExponentialRetryPolicy>.NativeClassPtr, 100663984);
			ExponentialRetryPolicy.NativeMethodInfoPtr_Invoke_Public_Virtual_Final_New_Void_Action_1_Action_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExponentialRetryPolicy>.NativeClassPtr, 100663985);
			ExponentialRetryPolicy.NativeMethodInfoPtr_AdjustDelay_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExponentialRetryPolicy>.NativeClassPtr, 100663986);
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x00002510 File Offset: 0x00000710
		public ExponentialRetryPolicy(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x0600075C RID: 1884 RVA: 0x00022A4C File Offset: 0x00020C4C
		// (set) Token: 0x0600075D RID: 1885 RVA: 0x00022A74 File Offset: 0x00020C74
		public unsafe int m_BaseRetryDelay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExponentialRetryPolicy.NativeFieldInfoPtr_m_BaseRetryDelay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExponentialRetryPolicy.NativeFieldInfoPtr_m_BaseRetryDelay)) = value;
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x0600075E RID: 1886 RVA: 0x00022A98 File Offset: 0x00020C98
		// (set) Token: 0x0600075F RID: 1887 RVA: 0x00022AC0 File Offset: 0x00020CC0
		public unsafe int m_MaxRetryDelay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExponentialRetryPolicy.NativeFieldInfoPtr_m_MaxRetryDelay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExponentialRetryPolicy.NativeFieldInfoPtr_m_MaxRetryDelay)) = value;
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000760 RID: 1888 RVA: 0x00022AE4 File Offset: 0x00020CE4
		// (set) Token: 0x06000761 RID: 1889 RVA: 0x00022B0C File Offset: 0x00020D0C
		public unsafe int m_ExponentialFactor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExponentialRetryPolicy.NativeFieldInfoPtr_m_ExponentialFactor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExponentialRetryPolicy.NativeFieldInfoPtr_m_ExponentialFactor)) = value;
			}
		}

		// Token: 0x040004C6 RID: 1222
		private static readonly IntPtr NativeFieldInfoPtr_m_BaseRetryDelay;

		// Token: 0x040004C7 RID: 1223
		private static readonly IntPtr NativeFieldInfoPtr_m_MaxRetryDelay;

		// Token: 0x040004C8 RID: 1224
		private static readonly IntPtr NativeFieldInfoPtr_m_ExponentialFactor;

		// Token: 0x040004C9 RID: 1225
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0;

		// Token: 0x040004CA RID: 1226
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_Final_New_Void_Action_1_Action_Action_0;

		// Token: 0x040004CB RID: 1227
		private static readonly IntPtr NativeMethodInfoPtr_AdjustDelay_Private_Int32_Int32_0;

		// Token: 0x020000C1 RID: 193
		[ObfuscatedName("UnityEngine.Purchasing.ExponentialRetryPolicy/<>c__DisplayClass4_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique : Object
		{
			// Token: 0x06000762 RID: 1890 RVA: 0x00022B30 File Offset: 0x00020D30
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000763 RID: 1891 RVA: 0x00022B7C File Offset: 0x00020D7C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069136, XrefRangeEnd = 1069142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Invoke_g__Retry_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.NativeMethodInfoPtr__Invoke_g__Retry_0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000764 RID: 1892 RVA: 0x00022BC0 File Offset: 0x00020DC0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069142, XrefRangeEnd = 1069152, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _Invoke_g__WaitAndRetry_1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.NativeMethodInfoPtr__Invoke_g__WaitAndRetry_1_Internal_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}

			// Token: 0x06000765 RID: 1893 RVA: 0x00022C18 File Offset: 0x00020E18
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique()
			{
				Il2CppClassPointerStore<ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExponentialRetryPolicy>.NativeClassPtr, "<>c__DisplayClass4_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique>.NativeClassPtr);
				ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.NativeFieldInfoPtr_onRetryAction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique>.NativeClassPtr, "onRetryAction");
				ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.NativeFieldInfoPtr_currentRetryDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique>.NativeClassPtr, "currentRetryDelay");
				ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.NativeFieldInfoPtr_field_Public_ExponentialRetryPolicy_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique>.NativeClassPtr, "<>4__this");
				ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.NativeFieldInfoPtr_actionToTry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique>.NativeClassPtr, "actionToTry");
				ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique>.NativeClassPtr, 100663987);
				ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.NativeMethodInfoPtr__Invoke_g__Retry_0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique>.NativeClassPtr, 100663988);
				ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.NativeMethodInfoPtr__Invoke_g__WaitAndRetry_1_Internal_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique>.NativeClassPtr, 100663989);
			}

			// Token: 0x06000766 RID: 1894 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001D0 RID: 464
			// (get) Token: 0x06000767 RID: 1895 RVA: 0x00022CD0 File Offset: 0x00020ED0
			// (set) Token: 0x06000768 RID: 1896 RVA: 0x00022D04 File Offset: 0x00020F04
			public unsafe Action onRetryAction
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.NativeFieldInfoPtr_onRetryAction);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.NativeFieldInfoPtr_onRetryAction), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001D1 RID: 465
			// (get) Token: 0x06000769 RID: 1897 RVA: 0x00022D2C File Offset: 0x00020F2C
			// (set) Token: 0x0600076A RID: 1898 RVA: 0x00022D54 File Offset: 0x00020F54
			public unsafe int currentRetryDelay
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.NativeFieldInfoPtr_currentRetryDelay);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.NativeFieldInfoPtr_currentRetryDelay)) = value;
				}
			}

			// Token: 0x170001D2 RID: 466
			// (get) Token: 0x0600076B RID: 1899 RVA: 0x00022D78 File Offset: 0x00020F78
			// (set) Token: 0x0600076C RID: 1900 RVA: 0x00022DAC File Offset: 0x00020FAC
			public unsafe ExponentialRetryPolicy field_Public_ExponentialRetryPolicy_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.NativeFieldInfoPtr_field_Public_ExponentialRetryPolicy_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExponentialRetryPolicy>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.NativeFieldInfoPtr_field_Public_ExponentialRetryPolicy_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001D3 RID: 467
			// (get) Token: 0x0600076D RID: 1901 RVA: 0x00022DD4 File Offset: 0x00020FD4
			// (set) Token: 0x0600076E RID: 1902 RVA: 0x00022E08 File Offset: 0x00021008
			public unsafe Action<Action> actionToTry
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.NativeFieldInfoPtr_actionToTry);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Action>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.NativeFieldInfoPtr_actionToTry), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040004CC RID: 1228
			private static readonly IntPtr NativeFieldInfoPtr_onRetryAction;

			// Token: 0x040004CD RID: 1229
			private static readonly IntPtr NativeFieldInfoPtr_currentRetryDelay;

			// Token: 0x040004CE RID: 1230
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ExponentialRetryPolicy_0;

			// Token: 0x040004CF RID: 1231
			private static readonly IntPtr NativeFieldInfoPtr_actionToTry;

			// Token: 0x040004D0 RID: 1232
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040004D1 RID: 1233
			private static readonly IntPtr NativeMethodInfoPtr__Invoke_g__Retry_0_Internal_Void_0;

			// Token: 0x040004D2 RID: 1234
			private static readonly IntPtr NativeMethodInfoPtr__Invoke_g__WaitAndRetry_1_Internal_Task_0;

			// Token: 0x020000C2 RID: 194
			[ObfuscatedName("UnityEngine.Purchasing.ExponentialRetryPolicy/<>c__DisplayClass4_0/<<Invoke>g__Retry|0>d")]
			public sealed class __Invoke_g__Retry_0_d : ValueType
			{
				// Token: 0x0600076F RID: 1903 RVA: 0x00022E30 File Offset: 0x00021030
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069093, XrefRangeEnd = 1069109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void MoveNext()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__Retry_0_d.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000770 RID: 1904 RVA: 0x00022E78 File Offset: 0x00021078
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__Retry_0_d.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06000771 RID: 1905 RVA: 0x00022ED8 File Offset: 0x000210D8
				// Note: this type is marked as 'beforefieldinit'.
				static __Invoke_g__Retry_0_d()
				{
					Il2CppClassPointerStore<ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__Retry_0_d>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique>.NativeClassPtr, "<<Invoke>g__Retry|0>d");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__Retry_0_d>.NativeClassPtr);
					ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__Retry_0_d.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__Retry_0_d>.NativeClassPtr, "<>1__state");
					ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__Retry_0_d.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__Retry_0_d>.NativeClassPtr, "<>t__builder");
					ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__Retry_0_d.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__Retry_0_d>.NativeClassPtr, "<>4__this");
					ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__Retry_0_d.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__Retry_0_d>.NativeClassPtr, "<>u__1");
					ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__Retry_0_d.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__Retry_0_d>.NativeClassPtr, 100663990);
					ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__Retry_0_d.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__Retry_0_d>.NativeClassPtr, 100663991);
				}

				// Token: 0x06000772 RID: 1906 RVA: 0x000036AF File Offset: 0x000018AF
				public __Invoke_g__Retry_0_d(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x06000773 RID: 1907 RVA: 0x00022F7B File Offset: 0x0002117B
				public __Invoke_g__Retry_0_d()
					: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__Retry_0_d>.NativeClassPtr))
				{
				}

				// Token: 0x170001D4 RID: 468
				// (get) Token: 0x06000774 RID: 1908 RVA: 0x00022F90 File Offset: 0x00021190
				// (set) Token: 0x06000775 RID: 1909 RVA: 0x00022FB8 File Offset: 0x000211B8
				public unsafe int field_Public_Int32_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__Retry_0_d.NativeFieldInfoPtr_field_Public_Int32_0);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__Retry_0_d.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
					}
				}

				// Token: 0x170001D5 RID: 469
				// (get) Token: 0x06000776 RID: 1910 RVA: 0x00022FDC File Offset: 0x000211DC
				// (set) Token: 0x06000777 RID: 1911 RVA: 0x0002300E File Offset: 0x0002120E
				public AsyncVoidMethodBuilder __t__builder
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__Retry_0_d.NativeFieldInfoPtr___t__builder);
						return new AsyncVoidMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncVoidMethodBuilder>.NativeClassPtr, intPtr));
					}
					set
					{
						cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__Retry_0_d.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncVoidMethodBuilder>.NativeClassPtr, (UIntPtr)0));
					}
				}

				// Token: 0x170001D6 RID: 470
				// (get) Token: 0x06000778 RID: 1912 RVA: 0x00023044 File Offset: 0x00021244
				// (set) Token: 0x06000779 RID: 1913 RVA: 0x00023078 File Offset: 0x00021278
				public unsafe ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique field_Public_ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__Retry_0_d.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique_0);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__Retry_0_d.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170001D7 RID: 471
				// (get) Token: 0x0600077A RID: 1914 RVA: 0x000230A0 File Offset: 0x000212A0
				// (set) Token: 0x0600077B RID: 1915 RVA: 0x000230D2 File Offset: 0x000212D2
				public TaskAwaiter __u__1
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__Retry_0_d.NativeFieldInfoPtr___u__1);
						return new TaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, intPtr));
					}
					set
					{
						cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__Retry_0_d.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, (UIntPtr)0));
					}
				}

				// Token: 0x040004D3 RID: 1235
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

				// Token: 0x040004D4 RID: 1236
				private static readonly IntPtr NativeFieldInfoPtr___t__builder;

				// Token: 0x040004D5 RID: 1237
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique_0;

				// Token: 0x040004D6 RID: 1238
				private static readonly IntPtr NativeFieldInfoPtr___u__1;

				// Token: 0x040004D7 RID: 1239
				private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

				// Token: 0x040004D8 RID: 1240
				private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
			}

			// Token: 0x020000C3 RID: 195
			[ObfuscatedName("UnityEngine.Purchasing.ExponentialRetryPolicy/<>c__DisplayClass4_0/<<Invoke>g__WaitAndRetry|1>d")]
			public sealed class __Invoke_g__WaitAndRetry_1_d : ValueType
			{
				// Token: 0x0600077C RID: 1916 RVA: 0x00023108 File Offset: 0x00021308
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069109, XrefRangeEnd = 1069132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void MoveNext()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__WaitAndRetry_1_d.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600077D RID: 1917 RVA: 0x00023150 File Offset: 0x00021350
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069132, XrefRangeEnd = 1069136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__WaitAndRetry_1_d.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x0600077E RID: 1918 RVA: 0x000231B0 File Offset: 0x000213B0
				// Note: this type is marked as 'beforefieldinit'.
				static __Invoke_g__WaitAndRetry_1_d()
				{
					Il2CppClassPointerStore<ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__WaitAndRetry_1_d>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique>.NativeClassPtr, "<<Invoke>g__WaitAndRetry|1>d");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__WaitAndRetry_1_d>.NativeClassPtr);
					ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__WaitAndRetry_1_d.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__WaitAndRetry_1_d>.NativeClassPtr, "<>1__state");
					ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__WaitAndRetry_1_d.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__WaitAndRetry_1_d>.NativeClassPtr, "<>t__builder");
					ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__WaitAndRetry_1_d.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__WaitAndRetry_1_d>.NativeClassPtr, "<>4__this");
					ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__WaitAndRetry_1_d.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__WaitAndRetry_1_d>.NativeClassPtr, "<>u__1");
					ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__WaitAndRetry_1_d.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__WaitAndRetry_1_d>.NativeClassPtr, 100663992);
					ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__WaitAndRetry_1_d.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__WaitAndRetry_1_d>.NativeClassPtr, 100663993);
				}

				// Token: 0x0600077F RID: 1919 RVA: 0x000036AF File Offset: 0x000018AF
				public __Invoke_g__WaitAndRetry_1_d(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x06000780 RID: 1920 RVA: 0x00023253 File Offset: 0x00021453
				public __Invoke_g__WaitAndRetry_1_d()
					: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__WaitAndRetry_1_d>.NativeClassPtr))
				{
				}

				// Token: 0x170001D8 RID: 472
				// (get) Token: 0x06000781 RID: 1921 RVA: 0x00023268 File Offset: 0x00021468
				// (set) Token: 0x06000782 RID: 1922 RVA: 0x00023290 File Offset: 0x00021490
				public unsafe int field_Public_Int32_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__WaitAndRetry_1_d.NativeFieldInfoPtr_field_Public_Int32_0);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__WaitAndRetry_1_d.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
					}
				}

				// Token: 0x170001D9 RID: 473
				// (get) Token: 0x06000783 RID: 1923 RVA: 0x000232B4 File Offset: 0x000214B4
				// (set) Token: 0x06000784 RID: 1924 RVA: 0x000232E6 File Offset: 0x000214E6
				public AsyncTaskMethodBuilder __t__builder
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__WaitAndRetry_1_d.NativeFieldInfoPtr___t__builder);
						return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
					}
					set
					{
						cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__WaitAndRetry_1_d.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
					}
				}

				// Token: 0x170001DA RID: 474
				// (get) Token: 0x06000785 RID: 1925 RVA: 0x0002331C File Offset: 0x0002151C
				// (set) Token: 0x06000786 RID: 1926 RVA: 0x00023350 File Offset: 0x00021550
				public unsafe ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique field_Public_ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__WaitAndRetry_1_d.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique_0);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__WaitAndRetry_1_d.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170001DB RID: 475
				// (get) Token: 0x06000787 RID: 1927 RVA: 0x00023378 File Offset: 0x00021578
				// (set) Token: 0x06000788 RID: 1928 RVA: 0x000233AA File Offset: 0x000215AA
				public TaskAwaiter __u__1
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__WaitAndRetry_1_d.NativeFieldInfoPtr___u__1);
						return new TaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, intPtr));
					}
					set
					{
						cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExponentialRetryPolicy.ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique.__Invoke_g__WaitAndRetry_1_d.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, (UIntPtr)0));
					}
				}

				// Token: 0x040004D9 RID: 1241
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

				// Token: 0x040004DA RID: 1242
				private static readonly IntPtr NativeFieldInfoPtr___t__builder;

				// Token: 0x040004DB RID: 1243
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedAconIncuEx1AcacAcUnique_0;

				// Token: 0x040004DC RID: 1244
				private static readonly IntPtr NativeFieldInfoPtr___u__1;

				// Token: 0x040004DD RID: 1245
				private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

				// Token: 0x040004DE RID: 1246
				private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
			}
		}
	}
}

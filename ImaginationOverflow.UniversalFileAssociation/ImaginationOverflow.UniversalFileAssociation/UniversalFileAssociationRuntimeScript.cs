using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using UnityEngine;

namespace ImaginationOverflow.UniversalFileAssociation
{
	// Token: 0x02000003 RID: 3
	public class UniversalFileAssociationRuntimeScript : MonoBehaviour
	{
		// Token: 0x0600001D RID: 29 RVA: 0x00002898 File Offset: 0x00000A98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185288, XrefRangeEnd = 1185293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalFileAssociationRuntimeScript.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x000028DC File Offset: 0x00000ADC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185293, XrefRangeEnd = 1185295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnApplicationPause(bool pauseStatus)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pauseStatus;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalFileAssociationRuntimeScript.NativeMethodInfoPtr_OnApplicationPause_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002930 File Offset: 0x00000B30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185295, XrefRangeEnd = 1185297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnApplicationFocus(bool focus)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref focus;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalFileAssociationRuntimeScript.NativeMethodInfoPtr_OnApplicationFocus_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002984 File Offset: 0x00000B84
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1185302, RefRangeEnd = 1185304, XrefRangeStart = 1185297, XrefRangeEnd = 1185302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator CallFileManagerAfterDelay()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalFileAssociationRuntimeScript.NativeMethodInfoPtr_CallFileManagerAfterDelay_Public_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000029DC File Offset: 0x00000BDC
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UniversalFileAssociationRuntimeScript()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UniversalFileAssociationRuntimeScript>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalFileAssociationRuntimeScript.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002A28 File Offset: 0x00000C28
		// Note: this type is marked as 'beforefieldinit'.
		static UniversalFileAssociationRuntimeScript()
		{
			Il2CppClassPointerStore<UniversalFileAssociationRuntimeScript>.NativeClassPtr = IL2CPP.GetIl2CppClass("ImaginationOverflow.UniversalFileAssociation.dll", "ImaginationOverflow.UniversalFileAssociation", "UniversalFileAssociationRuntimeScript");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UniversalFileAssociationRuntimeScript>.NativeClassPtr);
			UniversalFileAssociationRuntimeScript.NativeFieldInfoPtr__onJob = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalFileAssociationRuntimeScript>.NativeClassPtr, "_onJob");
			UniversalFileAssociationRuntimeScript.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalFileAssociationRuntimeScript>.NativeClassPtr, 100663312);
			UniversalFileAssociationRuntimeScript.NativeMethodInfoPtr_OnApplicationPause_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalFileAssociationRuntimeScript>.NativeClassPtr, 100663313);
			UniversalFileAssociationRuntimeScript.NativeMethodInfoPtr_OnApplicationFocus_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalFileAssociationRuntimeScript>.NativeClassPtr, 100663314);
			UniversalFileAssociationRuntimeScript.NativeMethodInfoPtr_CallFileManagerAfterDelay_Public_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalFileAssociationRuntimeScript>.NativeClassPtr, 100663315);
			UniversalFileAssociationRuntimeScript.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalFileAssociationRuntimeScript>.NativeClassPtr, 100663316);
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002AD0 File Offset: 0x00000CD0
		public UniversalFileAssociationRuntimeScript(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002ADC File Offset: 0x00000CDC
		// (set) Token: 0x06000025 RID: 37 RVA: 0x00002B04 File Offset: 0x00000D04
		public unsafe bool _onJob
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalFileAssociationRuntimeScript.NativeFieldInfoPtr__onJob);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalFileAssociationRuntimeScript.NativeFieldInfoPtr__onJob)) = value;
			}
		}

		// Token: 0x04000015 RID: 21
		private static readonly IntPtr NativeFieldInfoPtr__onJob;

		// Token: 0x04000016 RID: 22
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeMethodInfoPtr_OnApplicationPause_Private_Void_Boolean_0;

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeMethodInfoPtr_OnApplicationFocus_Private_Void_Boolean_0;

		// Token: 0x04000019 RID: 25
		private static readonly IntPtr NativeMethodInfoPtr_CallFileManagerAfterDelay_Public_IEnumerator_0;

		// Token: 0x0400001A RID: 26
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000004 RID: 4
		[ObfuscatedName("ImaginationOverflow.UniversalFileAssociation.UniversalFileAssociationRuntimeScript/<CallFileManagerAfterDelay>d__4")]
		public sealed class _CallFileManagerAfterDelay_d__4 : global::Il2CppSystem.Object
		{
			// Token: 0x06000026 RID: 38 RVA: 0x00002B28 File Offset: 0x00000D28
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _CallFileManagerAfterDelay_d__4(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UniversalFileAssociationRuntimeScript._CallFileManagerAfterDelay_d__4>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalFileAssociationRuntimeScript._CallFileManagerAfterDelay_d__4.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000027 RID: 39 RVA: 0x00002B88 File Offset: 0x00000D88
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalFileAssociationRuntimeScript._CallFileManagerAfterDelay_d__4.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000028 RID: 40 RVA: 0x00002BCC File Offset: 0x00000DCC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185276, XrefRangeEnd = 1185282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalFileAssociationRuntimeScript._CallFileManagerAfterDelay_d__4.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x1700000D RID: 13
			// (get) Token: 0x06000029 RID: 41 RVA: 0x00002C1C File Offset: 0x00000E1C
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalFileAssociationRuntimeScript._CallFileManagerAfterDelay_d__4.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600002A RID: 42 RVA: 0x00002C74 File Offset: 0x00000E74
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185282, XrefRangeEnd = 1185288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalFileAssociationRuntimeScript._CallFileManagerAfterDelay_d__4.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700000E RID: 14
			// (get) Token: 0x0600002B RID: 43 RVA: 0x00002CB8 File Offset: 0x00000EB8
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalFileAssociationRuntimeScript._CallFileManagerAfterDelay_d__4.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600002C RID: 44 RVA: 0x00002D10 File Offset: 0x00000F10
			// Note: this type is marked as 'beforefieldinit'.
			static _CallFileManagerAfterDelay_d__4()
			{
				Il2CppClassPointerStore<UniversalFileAssociationRuntimeScript._CallFileManagerAfterDelay_d__4>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UniversalFileAssociationRuntimeScript>.NativeClassPtr, "<CallFileManagerAfterDelay>d__4");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UniversalFileAssociationRuntimeScript._CallFileManagerAfterDelay_d__4>.NativeClassPtr);
				UniversalFileAssociationRuntimeScript._CallFileManagerAfterDelay_d__4.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalFileAssociationRuntimeScript._CallFileManagerAfterDelay_d__4>.NativeClassPtr, "<>1__state");
				UniversalFileAssociationRuntimeScript._CallFileManagerAfterDelay_d__4.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalFileAssociationRuntimeScript._CallFileManagerAfterDelay_d__4>.NativeClassPtr, "<>2__current");
				UniversalFileAssociationRuntimeScript._CallFileManagerAfterDelay_d__4.NativeFieldInfoPtr_field_Public_UniversalFileAssociationRuntimeScript_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalFileAssociationRuntimeScript._CallFileManagerAfterDelay_d__4>.NativeClassPtr, "<>4__this");
				UniversalFileAssociationRuntimeScript._CallFileManagerAfterDelay_d__4.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalFileAssociationRuntimeScript._CallFileManagerAfterDelay_d__4>.NativeClassPtr, 100663317);
				UniversalFileAssociationRuntimeScript._CallFileManagerAfterDelay_d__4.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalFileAssociationRuntimeScript._CallFileManagerAfterDelay_d__4>.NativeClassPtr, 100663318);
				UniversalFileAssociationRuntimeScript._CallFileManagerAfterDelay_d__4.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalFileAssociationRuntimeScript._CallFileManagerAfterDelay_d__4>.NativeClassPtr, 100663319);
				UniversalFileAssociationRuntimeScript._CallFileManagerAfterDelay_d__4.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalFileAssociationRuntimeScript._CallFileManagerAfterDelay_d__4>.NativeClassPtr, 100663320);
				UniversalFileAssociationRuntimeScript._CallFileManagerAfterDelay_d__4.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalFileAssociationRuntimeScript._CallFileManagerAfterDelay_d__4>.NativeClassPtr, 100663321);
				UniversalFileAssociationRuntimeScript._CallFileManagerAfterDelay_d__4.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalFileAssociationRuntimeScript._CallFileManagerAfterDelay_d__4>.NativeClassPtr, 100663322);
			}

			// Token: 0x0600002D RID: 45 RVA: 0x00002692 File Offset: 0x00000892
			public _CallFileManagerAfterDelay_d__4(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700000A RID: 10
			// (get) Token: 0x0600002E RID: 46 RVA: 0x00002DF0 File Offset: 0x00000FF0
			// (set) Token: 0x0600002F RID: 47 RVA: 0x00002E18 File Offset: 0x00001018
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalFileAssociationRuntimeScript._CallFileManagerAfterDelay_d__4.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalFileAssociationRuntimeScript._CallFileManagerAfterDelay_d__4.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x1700000B RID: 11
			// (get) Token: 0x06000030 RID: 48 RVA: 0x00002E3C File Offset: 0x0000103C
			// (set) Token: 0x06000031 RID: 49 RVA: 0x00002E70 File Offset: 0x00001070
			public unsafe global::Il2CppSystem.Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalFileAssociationRuntimeScript._CallFileManagerAfterDelay_d__4.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalFileAssociationRuntimeScript._CallFileManagerAfterDelay_d__4.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700000C RID: 12
			// (get) Token: 0x06000032 RID: 50 RVA: 0x00002E98 File Offset: 0x00001098
			// (set) Token: 0x06000033 RID: 51 RVA: 0x00002ECC File Offset: 0x000010CC
			public unsafe UniversalFileAssociationRuntimeScript field_Public_UniversalFileAssociationRuntimeScript_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalFileAssociationRuntimeScript._CallFileManagerAfterDelay_d__4.NativeFieldInfoPtr_field_Public_UniversalFileAssociationRuntimeScript_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UniversalFileAssociationRuntimeScript>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalFileAssociationRuntimeScript._CallFileManagerAfterDelay_d__4.NativeFieldInfoPtr_field_Public_UniversalFileAssociationRuntimeScript_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400001B RID: 27
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x0400001C RID: 28
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x0400001D RID: 29
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_UniversalFileAssociationRuntimeScript_0;

			// Token: 0x0400001E RID: 30
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400001F RID: 31
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000020 RID: 32
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04000021 RID: 33
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04000022 RID: 34
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000023 RID: 35
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}

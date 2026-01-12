using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;
using Unity.Profiling;

namespace UnityEngine.UIElements
{
	// Token: 0x02000105 RID: 261
	public sealed class VisualTreeUpdater : Object
	{
		// Token: 0x06000C37 RID: 3127 RVA: 0x0003DB00 File Offset: 0x0003BD00
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 634990, RefRangeEnd = 634991, XrefRangeStart = 634957, XrefRangeEnd = 634990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VisualTreeUpdater(BaseVisualElementPanel panel)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualTreeUpdater>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(panel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeUpdater.NativeMethodInfoPtr__ctor_Public_Void_BaseVisualElementPanel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C38 RID: 3128 RVA: 0x0003DB64 File Offset: 0x0003BD64
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 634994, RefRangeEnd = 634996, XrefRangeStart = 634991, XrefRangeEnd = 634994, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeUpdater.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C39 RID: 3129 RVA: 0x0003DBA8 File Offset: 0x0003BDA8
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 635010, RefRangeEnd = 635026, XrefRangeStart = 634996, XrefRangeEnd = 635010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateVisualTreePhase(VisualTreeUpdatePhase phase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref phase;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeUpdater.NativeMethodInfoPtr_UpdateVisualTreePhase_Public_Void_VisualTreeUpdatePhase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C3A RID: 3130 RVA: 0x0003DBFC File Offset: 0x0003BDFC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 635029, RefRangeEnd = 635030, XrefRangeStart = 635026, XrefRangeEnd = 635029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnVersionChanged(VisualElement ve, VersionChangeType versionChangeType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref versionChangeType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeUpdater.NativeMethodInfoPtr_OnVersionChanged_Public_Void_VisualElement_VersionChangeType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C3B RID: 3131 RVA: 0x0003DC68 File Offset: 0x0003BE68
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 635040, RefRangeEnd = 635054, XrefRangeStart = 635030, XrefRangeEnd = 635040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetUpdater<T>(VisualTreeUpdatePhase phase) where T : new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref phase;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeUpdater.MethodInfoStoreGeneric_SetUpdater_Public_Void_VisualTreeUpdatePhase_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C3C RID: 3132 RVA: 0x0003DCBC File Offset: 0x0003BEBC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 635054, RefRangeEnd = 635055, XrefRangeStart = 635054, XrefRangeEnd = 635054, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IVisualTreeUpdater GetUpdater(VisualTreeUpdatePhase phase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref phase;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeUpdater.NativeMethodInfoPtr_GetUpdater_Public_IVisualTreeUpdater_VisualTreeUpdatePhase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IVisualTreeUpdater>(intPtr3) : null;
			}
		}

		// Token: 0x06000C3D RID: 3133 RVA: 0x0003DD24 File Offset: 0x0003BF24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 635055, XrefRangeEnd = 635076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetDefaultUpdaters()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeUpdater.NativeMethodInfoPtr_SetDefaultUpdaters_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C3E RID: 3134 RVA: 0x0003DD68 File Offset: 0x0003BF68
		// Note: this type is marked as 'beforefieldinit'.
		static VisualTreeUpdater()
		{
			Il2CppClassPointerStore<VisualTreeUpdater>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "VisualTreeUpdater");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualTreeUpdater>.NativeClassPtr);
			VisualTreeUpdater.NativeFieldInfoPtr_m_Panel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeUpdater>.NativeClassPtr, "m_Panel");
			VisualTreeUpdater.NativeFieldInfoPtr_m_UpdaterArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeUpdater>.NativeClassPtr, "m_UpdaterArray");
			VisualTreeUpdater.NativeMethodInfoPtr__ctor_Public_Void_BaseVisualElementPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeUpdater>.NativeClassPtr, 100664804);
			VisualTreeUpdater.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeUpdater>.NativeClassPtr, 100664805);
			VisualTreeUpdater.NativeMethodInfoPtr_UpdateVisualTreePhase_Public_Void_VisualTreeUpdatePhase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeUpdater>.NativeClassPtr, 100664806);
			VisualTreeUpdater.NativeMethodInfoPtr_OnVersionChanged_Public_Void_VisualElement_VersionChangeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeUpdater>.NativeClassPtr, 100664807);
			VisualTreeUpdater.NativeMethodInfoPtr_SetUpdater_Public_Void_VisualTreeUpdatePhase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeUpdater>.NativeClassPtr, 100664808);
			VisualTreeUpdater.NativeMethodInfoPtr_GetUpdater_Public_IVisualTreeUpdater_VisualTreeUpdatePhase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeUpdater>.NativeClassPtr, 100664809);
			VisualTreeUpdater.NativeMethodInfoPtr_SetDefaultUpdaters_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeUpdater>.NativeClassPtr, 100664810);
		}

		// Token: 0x06000C3F RID: 3135 RVA: 0x000022B4 File Offset: 0x000004B4
		public VisualTreeUpdater(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06000C40 RID: 3136 RVA: 0x0003DE4C File Offset: 0x0003C04C
		// (set) Token: 0x06000C41 RID: 3137 RVA: 0x0003DE80 File Offset: 0x0003C080
		public unsafe BaseVisualElementPanel m_Panel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeUpdater.NativeFieldInfoPtr_m_Panel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BaseVisualElementPanel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeUpdater.NativeFieldInfoPtr_m_Panel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06000C42 RID: 3138 RVA: 0x0003DEA8 File Offset: 0x0003C0A8
		// (set) Token: 0x06000C43 RID: 3139 RVA: 0x0003DEDC File Offset: 0x0003C0DC
		public unsafe VisualTreeUpdater.UpdaterArray m_UpdaterArray
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeUpdater.NativeFieldInfoPtr_m_UpdaterArray);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualTreeUpdater.UpdaterArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeUpdater.NativeFieldInfoPtr_m_UpdaterArray), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x06000C44 RID: 3140 RVA: 0x0003DF04 File Offset: 0x0003C104
		public void UpdateVisualTree()
		{
			for (int i = 0; i < 7; i++)
			{
				IVisualTreeUpdater visualTreeUpdater = this.m_UpdaterArray[i];
				ProfilerMarker.AutoScope autoScope = visualTreeUpdater.profilerMarker.Auto();
				visualTreeUpdater.Update();
			}
		}

		// Token: 0x06000C45 RID: 3141 RVA: 0x0003DF5C File Offset: 0x0003C15C
		public void SetUpdater(IVisualTreeUpdater updater, VisualTreeUpdatePhase phase)
		{
			IVisualTreeUpdater visualTreeUpdater = this.m_UpdaterArray[phase];
			if (visualTreeUpdater != null)
			{
				visualTreeUpdater.Dispose();
			}
			updater.panel = this.m_Panel;
			this.m_UpdaterArray[phase] = updater;
		}

		// Token: 0x040008E2 RID: 2274
		private static readonly IntPtr NativeFieldInfoPtr_m_Panel;

		// Token: 0x040008E3 RID: 2275
		private static readonly IntPtr NativeFieldInfoPtr_m_UpdaterArray;

		// Token: 0x040008E4 RID: 2276
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_BaseVisualElementPanel_0;

		// Token: 0x040008E5 RID: 2277
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x040008E6 RID: 2278
		private static readonly IntPtr NativeMethodInfoPtr_UpdateVisualTreePhase_Public_Void_VisualTreeUpdatePhase_0;

		// Token: 0x040008E7 RID: 2279
		private static readonly IntPtr NativeMethodInfoPtr_OnVersionChanged_Public_Void_VisualElement_VersionChangeType_0;

		// Token: 0x040008E8 RID: 2280
		private static readonly IntPtr NativeMethodInfoPtr_SetUpdater_Public_Void_VisualTreeUpdatePhase_0;

		// Token: 0x040008E9 RID: 2281
		private static readonly IntPtr NativeMethodInfoPtr_GetUpdater_Public_IVisualTreeUpdater_VisualTreeUpdatePhase_0;

		// Token: 0x040008EA RID: 2282
		private static readonly IntPtr NativeMethodInfoPtr_SetDefaultUpdaters_Private_Void_0;

		// Token: 0x02000106 RID: 262
		public class UpdaterArray : Object
		{
			// Token: 0x06000C46 RID: 3142 RVA: 0x0003DF94 File Offset: 0x0003C194
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 634945, XrefRangeEnd = 634950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UpdaterArray()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualTreeUpdater.UpdaterArray>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeUpdater.UpdaterArray.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700038A RID: 906
			public unsafe IVisualTreeUpdater this[VisualTreeUpdatePhase phase]
			{
				[CallerCount(124)]
				[CachedScanResults(RefRangeStart = 523451, RefRangeEnd = 523575, XrefRangeStart = 523451, XrefRangeEnd = 523575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref phase;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeUpdater.UpdaterArray.NativeMethodInfoPtr_get_Item_Public_get_IVisualTreeUpdater_VisualTreeUpdatePhase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<IVisualTreeUpdater>(intPtr3) : null;
					}
				}
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 634956, RefRangeEnd = 634957, XrefRangeStart = 634950, XrefRangeEnd = 634956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref phase;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeUpdater.UpdaterArray.NativeMethodInfoPtr_set_Item_Public_set_Void_VisualTreeUpdatePhase_IVisualTreeUpdater_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x1700038B RID: 907
			public unsafe IVisualTreeUpdater this[int index]
			{
				[CallerCount(124)]
				[CachedScanResults(RefRangeStart = 523451, RefRangeEnd = 523575, XrefRangeStart = 523451, XrefRangeEnd = 523575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeUpdater.UpdaterArray.NativeMethodInfoPtr_get_Item_Public_get_IVisualTreeUpdater_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<IVisualTreeUpdater>(intPtr3) : null;
					}
				}
			}

			// Token: 0x06000C4A RID: 3146 RVA: 0x0003E11C File Offset: 0x0003C31C
			// Note: this type is marked as 'beforefieldinit'.
			static UpdaterArray()
			{
				Il2CppClassPointerStore<VisualTreeUpdater.UpdaterArray>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VisualTreeUpdater>.NativeClassPtr, "UpdaterArray");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualTreeUpdater.UpdaterArray>.NativeClassPtr);
				VisualTreeUpdater.UpdaterArray.NativeFieldInfoPtr_m_VisualTreeUpdaters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeUpdater.UpdaterArray>.NativeClassPtr, "m_VisualTreeUpdaters");
				VisualTreeUpdater.UpdaterArray.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeUpdater.UpdaterArray>.NativeClassPtr, 100664811);
				VisualTreeUpdater.UpdaterArray.NativeMethodInfoPtr_set_Item_Public_set_Void_VisualTreeUpdatePhase_IVisualTreeUpdater_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeUpdater.UpdaterArray>.NativeClassPtr, 100664812);
				VisualTreeUpdater.UpdaterArray.NativeMethodInfoPtr_get_Item_Public_get_IVisualTreeUpdater_VisualTreeUpdatePhase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeUpdater.UpdaterArray>.NativeClassPtr, 100664813);
				VisualTreeUpdater.UpdaterArray.NativeMethodInfoPtr_get_Item_Public_get_IVisualTreeUpdater_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeUpdater.UpdaterArray>.NativeClassPtr, 100664814);
			}

			// Token: 0x06000C4B RID: 3147 RVA: 0x000022B4 File Offset: 0x000004B4
			public UpdaterArray(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000389 RID: 905
			// (get) Token: 0x06000C4C RID: 3148 RVA: 0x0003E1AC File Offset: 0x0003C3AC
			// (set) Token: 0x06000C4D RID: 3149 RVA: 0x0003E1E0 File Offset: 0x0003C3E0
			public unsafe Il2CppReferenceArray<IVisualTreeUpdater> m_VisualTreeUpdaters
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeUpdater.UpdaterArray.NativeFieldInfoPtr_m_VisualTreeUpdaters);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IVisualTreeUpdater>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeUpdater.UpdaterArray.NativeFieldInfoPtr_m_VisualTreeUpdaters), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040008EB RID: 2283
			private static readonly IntPtr NativeFieldInfoPtr_m_VisualTreeUpdaters;

			// Token: 0x040008EC RID: 2284
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040008ED RID: 2285
			private static readonly IntPtr NativeMethodInfoPtr_set_Item_Public_set_Void_VisualTreeUpdatePhase_IVisualTreeUpdater_0;

			// Token: 0x040008EE RID: 2286
			private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_IVisualTreeUpdater_VisualTreeUpdatePhase_0;

			// Token: 0x040008EF RID: 2287
			private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_IVisualTreeUpdater_Int32_0;
		}

		// Token: 0x02000107 RID: 263
		private sealed class MethodInfoStoreGeneric_SetUpdater_Public_Void_VisualTreeUpdatePhase_0<T>
		{
			// Token: 0x040008F0 RID: 2288
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(VisualTreeUpdater.NativeMethodInfoPtr_SetUpdater_Public_Void_VisualTreeUpdatePhase_0, Il2CppClassPointerStore<VisualTreeUpdater>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}

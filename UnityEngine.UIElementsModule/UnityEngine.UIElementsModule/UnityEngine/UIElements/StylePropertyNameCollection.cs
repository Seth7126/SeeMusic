using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x0200022E RID: 558
	public sealed class StylePropertyNameCollection : ValueType
	{
		// Token: 0x06001C58 RID: 7256 RVA: 0x00086B38 File Offset: 0x00084D38
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 71319, RefRangeEnd = 71322, XrefRangeStart = 71319, XrefRangeEnd = 71322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StylePropertyNameCollection(List<StylePropertyName> list)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StylePropertyNameCollection>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyNameCollection.NativeMethodInfoPtr__ctor_Internal_Void_List_1_StylePropertyName_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001C59 RID: 7257 RVA: 0x00086BA0 File Offset: 0x00084DA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652199, XrefRangeEnd = 652203, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StylePropertyNameCollection.Enumerator GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyNameCollection.NativeMethodInfoPtr_GetEnumerator_Public_Enumerator_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new StylePropertyNameCollection.Enumerator(intPtr);
		}

		// Token: 0x06001C5A RID: 7258 RVA: 0x00086BF0 File Offset: 0x00084DF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652203, XrefRangeEnd = 652210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator<StylePropertyName> System_Collections_Generic_IEnumerable_UnityEngine_UIElements_StylePropertyName__GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyNameCollection.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_UnityEngine_UIElements_StylePropertyName__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_StylePropertyName_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<StylePropertyName>>(intPtr3) : null;
		}

		// Token: 0x06001C5B RID: 7259 RVA: 0x00086C4C File Offset: 0x00084E4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652210, XrefRangeEnd = 652217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyNameCollection.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06001C5C RID: 7260 RVA: 0x00086CA8 File Offset: 0x00084EA8
		// Note: this type is marked as 'beforefieldinit'.
		static StylePropertyNameCollection()
		{
			Il2CppClassPointerStore<StylePropertyNameCollection>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "StylePropertyNameCollection");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StylePropertyNameCollection>.NativeClassPtr);
			StylePropertyNameCollection.NativeFieldInfoPtr_propertiesList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyNameCollection>.NativeClassPtr, "propertiesList");
			StylePropertyNameCollection.NativeMethodInfoPtr__ctor_Internal_Void_List_1_StylePropertyName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyNameCollection>.NativeClassPtr, 100666620);
			StylePropertyNameCollection.NativeMethodInfoPtr_GetEnumerator_Public_Enumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyNameCollection>.NativeClassPtr, 100666621);
			StylePropertyNameCollection.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_UnityEngine_UIElements_StylePropertyName__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_StylePropertyName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyNameCollection>.NativeClassPtr, 100666622);
			StylePropertyNameCollection.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyNameCollection>.NativeClassPtr, 100666623);
		}

		// Token: 0x06001C5D RID: 7261 RVA: 0x0000679C File Offset: 0x0000499C
		public StylePropertyNameCollection(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001C5E RID: 7262 RVA: 0x00086D3C File Offset: 0x00084F3C
		public StylePropertyNameCollection()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StylePropertyNameCollection>.NativeClassPtr))
		{
		}

		// Token: 0x17000889 RID: 2185
		// (get) Token: 0x06001C5F RID: 7263 RVA: 0x00086D50 File Offset: 0x00084F50
		// (set) Token: 0x06001C60 RID: 7264 RVA: 0x00086D84 File Offset: 0x00084F84
		public unsafe List<StylePropertyName> propertiesList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyNameCollection.NativeFieldInfoPtr_propertiesList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<StylePropertyName>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyNameCollection.NativeFieldInfoPtr_propertiesList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x06001C61 RID: 7265 RVA: 0x00003789 File Offset: 0x00001989
		public bool Contains(StylePropertyName stylePropertyName)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0400138D RID: 5005
		private static readonly IntPtr NativeFieldInfoPtr_propertiesList;

		// Token: 0x0400138E RID: 5006
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_List_1_StylePropertyName_0;

		// Token: 0x0400138F RID: 5007
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Enumerator_0;

		// Token: 0x04001390 RID: 5008
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_UnityEngine_UIElements_StylePropertyName__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_StylePropertyName_0;

		// Token: 0x04001391 RID: 5009
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;

		// Token: 0x0200022F RID: 559
		public sealed class Enumerator : ValueType
		{
			// Token: 0x06001C62 RID: 7266 RVA: 0x00086DAC File Offset: 0x00084FAC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652187, XrefRangeEnd = 652188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Enumerator(List<StylePropertyName>.Enumerator enumerator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StylePropertyNameCollection.Enumerator>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(enumerator);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyNameCollection.Enumerator.NativeMethodInfoPtr__ctor_Internal_Void_Enumerator_StylePropertyName_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001C63 RID: 7267 RVA: 0x00086E14 File Offset: 0x00085014
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652188, XrefRangeEnd = 652191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyNameCollection.Enumerator.NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x1700088B RID: 2187
			// (get) Token: 0x06001C64 RID: 7268 RVA: 0x00086E6C File Offset: 0x0008506C
			public unsafe StylePropertyName Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652191, XrefRangeEnd = 652192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyNameCollection.Enumerator.NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_StylePropertyName_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new StylePropertyName(intPtr);
				}
			}

			// Token: 0x1700088C RID: 2188
			// (get) Token: 0x06001C65 RID: 7269 RVA: 0x00086EBC File Offset: 0x000850BC
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652192, XrefRangeEnd = 652196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyNameCollection.Enumerator.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06001C66 RID: 7270 RVA: 0x00086F18 File Offset: 0x00085118
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyNameCollection.Enumerator.NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001C67 RID: 7271 RVA: 0x00086F60 File Offset: 0x00085160
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652196, XrefRangeEnd = 652199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyNameCollection.Enumerator.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001C68 RID: 7272 RVA: 0x00086FA8 File Offset: 0x000851A8
			// Note: this type is marked as 'beforefieldinit'.
			static Enumerator()
			{
				Il2CppClassPointerStore<StylePropertyNameCollection.Enumerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StylePropertyNameCollection>.NativeClassPtr, "Enumerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StylePropertyNameCollection.Enumerator>.NativeClassPtr);
				StylePropertyNameCollection.Enumerator.NativeFieldInfoPtr_m_Enumerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyNameCollection.Enumerator>.NativeClassPtr, "m_Enumerator");
				StylePropertyNameCollection.Enumerator.NativeMethodInfoPtr__ctor_Internal_Void_Enumerator_StylePropertyName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyNameCollection.Enumerator>.NativeClassPtr, 100666624);
				StylePropertyNameCollection.Enumerator.NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyNameCollection.Enumerator>.NativeClassPtr, 100666625);
				StylePropertyNameCollection.Enumerator.NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_StylePropertyName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyNameCollection.Enumerator>.NativeClassPtr, 100666626);
				StylePropertyNameCollection.Enumerator.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyNameCollection.Enumerator>.NativeClassPtr, 100666627);
				StylePropertyNameCollection.Enumerator.NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyNameCollection.Enumerator>.NativeClassPtr, 100666628);
				StylePropertyNameCollection.Enumerator.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyNameCollection.Enumerator>.NativeClassPtr, 100666629);
			}

			// Token: 0x06001C69 RID: 7273 RVA: 0x0000679C File Offset: 0x0000499C
			public Enumerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001C6A RID: 7274 RVA: 0x0008705F File Offset: 0x0008525F
			public Enumerator()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StylePropertyNameCollection.Enumerator>.NativeClassPtr))
			{
			}

			// Token: 0x1700088A RID: 2186
			// (get) Token: 0x06001C6B RID: 7275 RVA: 0x00087074 File Offset: 0x00085274
			// (set) Token: 0x06001C6C RID: 7276 RVA: 0x000870A8 File Offset: 0x000852A8
			public unsafe List<StylePropertyName>.Enumerator m_Enumerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyNameCollection.Enumerator.NativeFieldInfoPtr_m_Enumerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<StylePropertyName>.Enumerator>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyNameCollection.Enumerator.NativeFieldInfoPtr_m_Enumerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001392 RID: 5010
			private static readonly IntPtr NativeFieldInfoPtr_m_Enumerator;

			// Token: 0x04001393 RID: 5011
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Enumerator_StylePropertyName_0;

			// Token: 0x04001394 RID: 5012
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0;

			// Token: 0x04001395 RID: 5013
			private static readonly IntPtr NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_StylePropertyName_0;

			// Token: 0x04001396 RID: 5014
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04001397 RID: 5015
			private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0;

			// Token: 0x04001398 RID: 5016
			private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;
		}
	}
}

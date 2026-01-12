using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Unity.Collections;
using UnityEngine.TextCore.Text;

namespace UnityEngine.UIElements
{
	// Token: 0x020002B7 RID: 695
	public sealed class TextNativeHandle : ValueType
	{
		// Token: 0x17000BA3 RID: 2979
		// (get) Token: 0x06002583 RID: 9603 RVA: 0x000B17B0 File Offset: 0x000AF9B0
		// (set) Token: 0x06002584 RID: 9604 RVA: 0x000B1808 File Offset: 0x000AFA08
		public unsafe Vector2 MeasuredSizes
		{
			[CallerCount(88)]
			[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextNativeHandle.NativeMethodInfoPtr_get_MeasuredSizes_Public_Virtual_Final_New_get_Vector2_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 492490, RefRangeEnd = 492497, XrefRangeStart = 492490, XrefRangeEnd = 492497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextNativeHandle.NativeMethodInfoPtr_set_MeasuredSizes_Public_Virtual_Final_New_set_Void_Vector2_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000BA4 RID: 2980
		// (get) Token: 0x06002585 RID: 9605 RVA: 0x000B1864 File Offset: 0x000AFA64
		// (set) Token: 0x06002586 RID: 9606 RVA: 0x000B18BC File Offset: 0x000AFABC
		public unsafe Vector2 RoundedSizes
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 621220, RefRangeEnd = 621223, XrefRangeStart = 621220, XrefRangeEnd = 621223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextNativeHandle.NativeMethodInfoPtr_get_RoundedSizes_Public_Virtual_Final_New_get_Vector2_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextNativeHandle.NativeMethodInfoPtr_set_RoundedSizes_Public_Virtual_Final_New_set_Void_Vector2_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002587 RID: 9607 RVA: 0x000B1918 File Offset: 0x000AFB18
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 662707, RefRangeEnd = 662709, XrefRangeStart = 662704, XrefRangeEnd = 662707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ITextHandle New()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextNativeHandle.NativeMethodInfoPtr_New_Public_Static_ITextHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ITextHandle>(intPtr3) : null;
		}

		// Token: 0x06002588 RID: 9608 RVA: 0x000B1960 File Offset: 0x000AFB60
		[CallerCount(0)]
		public unsafe bool IsLegacy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextNativeHandle.NativeMethodInfoPtr_IsLegacy_Public_Virtual_Final_New_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002589 RID: 9609 RVA: 0x000B19B8 File Offset: 0x000AFBB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 662709, XrefRangeEnd = 662710, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetLineHeight(int characterIndex, MeshGenerationContextUtils.TextParams textParams, float textScaling, float pixelPerPoint)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref characterIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(textParams));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref textScaling;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pixelPerPoint;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextNativeHandle.NativeMethodInfoPtr_GetLineHeight_Public_Virtual_Final_New_Single_Int32_TextParams_Single_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600258A RID: 9610 RVA: 0x000B1A64 File Offset: 0x000AFC64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 662710, XrefRangeEnd = 662716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextInfo Update(MeshGenerationContextUtils.TextParams parms, float pixelsPerPoint)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(parms));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pixelsPerPoint;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextNativeHandle.NativeMethodInfoPtr_Update_Public_Virtual_Final_New_TextInfo_TextParams_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TextInfo>(intPtr3) : null;
		}

		// Token: 0x0600258B RID: 9611 RVA: 0x000B1AF0 File Offset: 0x000AFCF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 662733, RefRangeEnd = 662734, XrefRangeStart = 662716, XrefRangeEnd = 662733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NativeArray<TextVertex> GetVertices(MeshGenerationContextUtils.TextParams parms, float scaling)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(parms));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scaling;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextNativeHandle.NativeMethodInfoPtr_GetVertices_Public_NativeArray_1_TextVertex_TextParams_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new NativeArray<TextVertex>(intPtr);
		}

		// Token: 0x0600258C RID: 9612 RVA: 0x000B1B70 File Offset: 0x000AFD70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 662734, XrefRangeEnd = 662736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 GetCursorPosition(CursorPositionStylePainterParameters parms, float scaling)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(parms));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scaling;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextNativeHandle.NativeMethodInfoPtr_GetCursorPosition_Public_Virtual_Final_New_Vector2_CursorPositionStylePainterParameters_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600258D RID: 9613 RVA: 0x000B1BF4 File Offset: 0x000AFDF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 662736, XrefRangeEnd = 662738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float ComputeTextWidth(MeshGenerationContextUtils.TextParams parms, float scaling)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(parms));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scaling;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextNativeHandle.NativeMethodInfoPtr_ComputeTextWidth_Public_Virtual_Final_New_Single_TextParams_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600258E RID: 9614 RVA: 0x000B1C78 File Offset: 0x000AFE78
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 662740, RefRangeEnd = 662741, XrefRangeStart = 662738, XrefRangeEnd = 662740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float ComputeTextHeight(MeshGenerationContextUtils.TextParams parms, float scaling)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(parms));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scaling;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextNativeHandle.NativeMethodInfoPtr_ComputeTextHeight_Public_Virtual_Final_New_Single_TextParams_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600258F RID: 9615 RVA: 0x000B1CFC File Offset: 0x000AFEFC
		[CallerCount(71)]
		[CachedScanResults(RefRangeStart = 252147, RefRangeEnd = 252218, XrefRangeStart = 252147, XrefRangeEnd = 252218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsElided()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextNativeHandle.NativeMethodInfoPtr_IsElided_Public_Virtual_Final_New_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002590 RID: 9616 RVA: 0x000B1D54 File Offset: 0x000AFF54
		// Note: this type is marked as 'beforefieldinit'.
		static TextNativeHandle()
		{
			Il2CppClassPointerStore<TextNativeHandle>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "TextNativeHandle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextNativeHandle>.NativeClassPtr);
			TextNativeHandle.NativeFieldInfoPtr_field_Private_Vector2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextNativeHandle>.NativeClassPtr, "<MeasuredSizes>k__BackingField");
			TextNativeHandle.NativeFieldInfoPtr_field_Private_Vector2_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextNativeHandle>.NativeClassPtr, "<RoundedSizes>k__BackingField");
			TextNativeHandle.NativeFieldInfoPtr_textVertices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextNativeHandle>.NativeClassPtr, "textVertices");
			TextNativeHandle.NativeFieldInfoPtr_m_PreviousTextParamsHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextNativeHandle>.NativeClassPtr, "m_PreviousTextParamsHash");
			TextNativeHandle.NativeMethodInfoPtr_get_MeasuredSizes_Public_Virtual_Final_New_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextNativeHandle>.NativeClassPtr, 100667716);
			TextNativeHandle.NativeMethodInfoPtr_set_MeasuredSizes_Public_Virtual_Final_New_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextNativeHandle>.NativeClassPtr, 100667717);
			TextNativeHandle.NativeMethodInfoPtr_get_RoundedSizes_Public_Virtual_Final_New_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextNativeHandle>.NativeClassPtr, 100667718);
			TextNativeHandle.NativeMethodInfoPtr_set_RoundedSizes_Public_Virtual_Final_New_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextNativeHandle>.NativeClassPtr, 100667719);
			TextNativeHandle.NativeMethodInfoPtr_New_Public_Static_ITextHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextNativeHandle>.NativeClassPtr, 100667720);
			TextNativeHandle.NativeMethodInfoPtr_IsLegacy_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextNativeHandle>.NativeClassPtr, 100667721);
			TextNativeHandle.NativeMethodInfoPtr_GetLineHeight_Public_Virtual_Final_New_Single_Int32_TextParams_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextNativeHandle>.NativeClassPtr, 100667722);
			TextNativeHandle.NativeMethodInfoPtr_Update_Public_Virtual_Final_New_TextInfo_TextParams_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextNativeHandle>.NativeClassPtr, 100667723);
			TextNativeHandle.NativeMethodInfoPtr_GetVertices_Public_NativeArray_1_TextVertex_TextParams_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextNativeHandle>.NativeClassPtr, 100667724);
			TextNativeHandle.NativeMethodInfoPtr_GetCursorPosition_Public_Virtual_Final_New_Vector2_CursorPositionStylePainterParameters_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextNativeHandle>.NativeClassPtr, 100667725);
			TextNativeHandle.NativeMethodInfoPtr_ComputeTextWidth_Public_Virtual_Final_New_Single_TextParams_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextNativeHandle>.NativeClassPtr, 100667726);
			TextNativeHandle.NativeMethodInfoPtr_ComputeTextHeight_Public_Virtual_Final_New_Single_TextParams_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextNativeHandle>.NativeClassPtr, 100667727);
			TextNativeHandle.NativeMethodInfoPtr_IsElided_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextNativeHandle>.NativeClassPtr, 100667728);
		}

		// Token: 0x06002591 RID: 9617 RVA: 0x0000679C File Offset: 0x0000499C
		public TextNativeHandle(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002592 RID: 9618 RVA: 0x000B1ED8 File Offset: 0x000B00D8
		public TextNativeHandle()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextNativeHandle>.NativeClassPtr))
		{
		}

		// Token: 0x17000B9F RID: 2975
		// (get) Token: 0x06002593 RID: 9619 RVA: 0x000B1EEC File Offset: 0x000B00EC
		// (set) Token: 0x06002594 RID: 9620 RVA: 0x000B1F14 File Offset: 0x000B0114
		public unsafe Vector2 field_Private_Vector2_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextNativeHandle.NativeFieldInfoPtr_field_Private_Vector2_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextNativeHandle.NativeFieldInfoPtr_field_Private_Vector2_0)) = value;
			}
		}

		// Token: 0x17000BA0 RID: 2976
		// (get) Token: 0x06002595 RID: 9621 RVA: 0x000B1F38 File Offset: 0x000B0138
		// (set) Token: 0x06002596 RID: 9622 RVA: 0x000B1F60 File Offset: 0x000B0160
		public unsafe Vector2 field_Private_Vector2_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextNativeHandle.NativeFieldInfoPtr_field_Private_Vector2_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextNativeHandle.NativeFieldInfoPtr_field_Private_Vector2_1)) = value;
			}
		}

		// Token: 0x17000BA1 RID: 2977
		// (get) Token: 0x06002597 RID: 9623 RVA: 0x000B1F84 File Offset: 0x000B0184
		// (set) Token: 0x06002598 RID: 9624 RVA: 0x000B1FB8 File Offset: 0x000B01B8
		public unsafe NativeArray<TextVertex> textVertices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextNativeHandle.NativeFieldInfoPtr_textVertices);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<TextVertex>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextNativeHandle.NativeFieldInfoPtr_textVertices), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BA2 RID: 2978
		// (get) Token: 0x06002599 RID: 9625 RVA: 0x000B1FE0 File Offset: 0x000B01E0
		// (set) Token: 0x0600259A RID: 9626 RVA: 0x000B2008 File Offset: 0x000B0208
		public unsafe int m_PreviousTextParamsHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextNativeHandle.NativeFieldInfoPtr_m_PreviousTextParamsHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextNativeHandle.NativeFieldInfoPtr_m_PreviousTextParamsHash)) = value;
			}
		}

		// Token: 0x0600259B RID: 9627 RVA: 0x00013F77 File Offset: 0x00012177
		public void SetDirty()
		{
		}

		// Token: 0x0600259C RID: 9628 RVA: 0x000B202C File Offset: 0x000B022C
		public ITextHandle UnityEngine.UIElements.ITextHandle.New()
		{
			return TextNativeHandle.New();
		}

		// Token: 0x0600259D RID: 9629 RVA: 0x000B2044 File Offset: 0x000B0244
		public int VerticesCount(MeshGenerationContextUtils.TextParams parms, float pixelPerPoint)
		{
			NativeArray<TextVertex> vertices = this.GetVertices(parms, pixelPerPoint);
			return vertices.Length;
		}

		// Token: 0x04001A72 RID: 6770
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector2_0;

		// Token: 0x04001A73 RID: 6771
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector2_1;

		// Token: 0x04001A74 RID: 6772
		private static readonly IntPtr NativeFieldInfoPtr_textVertices;

		// Token: 0x04001A75 RID: 6773
		private static readonly IntPtr NativeFieldInfoPtr_m_PreviousTextParamsHash;

		// Token: 0x04001A76 RID: 6774
		private static readonly IntPtr NativeMethodInfoPtr_get_MeasuredSizes_Public_Virtual_Final_New_get_Vector2_0;

		// Token: 0x04001A77 RID: 6775
		private static readonly IntPtr NativeMethodInfoPtr_set_MeasuredSizes_Public_Virtual_Final_New_set_Void_Vector2_0;

		// Token: 0x04001A78 RID: 6776
		private static readonly IntPtr NativeMethodInfoPtr_get_RoundedSizes_Public_Virtual_Final_New_get_Vector2_0;

		// Token: 0x04001A79 RID: 6777
		private static readonly IntPtr NativeMethodInfoPtr_set_RoundedSizes_Public_Virtual_Final_New_set_Void_Vector2_0;

		// Token: 0x04001A7A RID: 6778
		private static readonly IntPtr NativeMethodInfoPtr_New_Public_Static_ITextHandle_0;

		// Token: 0x04001A7B RID: 6779
		private static readonly IntPtr NativeMethodInfoPtr_IsLegacy_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x04001A7C RID: 6780
		private static readonly IntPtr NativeMethodInfoPtr_GetLineHeight_Public_Virtual_Final_New_Single_Int32_TextParams_Single_Single_0;

		// Token: 0x04001A7D RID: 6781
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Virtual_Final_New_TextInfo_TextParams_Single_0;

		// Token: 0x04001A7E RID: 6782
		private static readonly IntPtr NativeMethodInfoPtr_GetVertices_Public_NativeArray_1_TextVertex_TextParams_Single_0;

		// Token: 0x04001A7F RID: 6783
		private static readonly IntPtr NativeMethodInfoPtr_GetCursorPosition_Public_Virtual_Final_New_Vector2_CursorPositionStylePainterParameters_Single_0;

		// Token: 0x04001A80 RID: 6784
		private static readonly IntPtr NativeMethodInfoPtr_ComputeTextWidth_Public_Virtual_Final_New_Single_TextParams_Single_0;

		// Token: 0x04001A81 RID: 6785
		private static readonly IntPtr NativeMethodInfoPtr_ComputeTextHeight_Public_Virtual_Final_New_Single_TextParams_Single_0;

		// Token: 0x04001A82 RID: 6786
		private static readonly IntPtr NativeMethodInfoPtr_IsElided_Public_Virtual_Final_New_Boolean_0;
	}
}

using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.TextCore.Text;

namespace UnityEngine.UIElements
{
	// Token: 0x020002B6 RID: 694
	public sealed class TextCoreHandle : ValueType
	{
		// Token: 0x17000B9B RID: 2971
		// (get) Token: 0x06002558 RID: 9560 RVA: 0x000B0AA8 File Offset: 0x000AECA8
		// (set) Token: 0x06002559 RID: 9561 RVA: 0x000B0B00 File Offset: 0x000AED00
		public unsafe Vector2 MeasuredSizes
		{
			[CallerCount(88)]
			[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextCoreHandle.NativeMethodInfoPtr_get_MeasuredSizes_Public_Virtual_Final_New_get_Vector2_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextCoreHandle.NativeMethodInfoPtr_set_MeasuredSizes_Public_Virtual_Final_New_set_Void_Vector2_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B9C RID: 2972
		// (get) Token: 0x0600255A RID: 9562 RVA: 0x000B0B5C File Offset: 0x000AED5C
		// (set) Token: 0x0600255B RID: 9563 RVA: 0x000B0BB4 File Offset: 0x000AEDB4
		public unsafe Vector2 RoundedSizes
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 621220, RefRangeEnd = 621223, XrefRangeStart = 621220, XrefRangeEnd = 621223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextCoreHandle.NativeMethodInfoPtr_get_RoundedSizes_Public_Virtual_Final_New_get_Vector2_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextCoreHandle.NativeMethodInfoPtr_set_RoundedSizes_Public_Virtual_Final_New_set_Void_Vector2_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600255C RID: 9564 RVA: 0x000B0C10 File Offset: 0x000AEE10
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 662550, RefRangeEnd = 662553, XrefRangeStart = 662542, XrefRangeEnd = 662550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ITextHandle New()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextCoreHandle.NativeMethodInfoPtr_New_Public_Static_ITextHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ITextHandle>(intPtr3) : null;
		}

		// Token: 0x17000B9D RID: 2973
		// (get) Token: 0x0600255D RID: 9565 RVA: 0x000B0C58 File Offset: 0x000AEE58
		public unsafe TextInfo textInfoMesh
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 662558, RefRangeEnd = 662562, XrefRangeStart = 662553, XrefRangeEnd = 662558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextCoreHandle.NativeMethodInfoPtr_get_textInfoMesh_Internal_get_TextInfo_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TextInfo>(intPtr3) : null;
			}
		}

		// Token: 0x17000B9E RID: 2974
		// (get) Token: 0x0600255E RID: 9566 RVA: 0x000B0CB4 File Offset: 0x000AEEB4
		public unsafe static TextInfo textInfoLayout
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 662562, XrefRangeEnd = 662578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextCoreHandle.NativeMethodInfoPtr_get_textInfoLayout_Internal_Static_get_TextInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TextInfo>(intPtr3) : null;
			}
		}

		// Token: 0x0600255F RID: 9567 RVA: 0x000B0CFC File Offset: 0x000AEEFC
		[CallerCount(71)]
		[CachedScanResults(RefRangeStart = 252147, RefRangeEnd = 252218, XrefRangeStart = 252147, XrefRangeEnd = 252218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsLegacy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextCoreHandle.NativeMethodInfoPtr_IsLegacy_Public_Virtual_Final_New_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002560 RID: 9568 RVA: 0x000B0D54 File Offset: 0x000AEF54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 662578, XrefRangeEnd = 662579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsDirty(MeshGenerationContextUtils.TextParams parms)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(parms));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextCoreHandle.NativeMethodInfoPtr_IsDirty_Public_Boolean_TextParams_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002561 RID: 9569 RVA: 0x000B0DC8 File Offset: 0x000AEFC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 662579, XrefRangeEnd = 662584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextCoreHandle.NativeMethodInfoPtr_GetCursorPosition_Public_Virtual_Final_New_Vector2_CursorPositionStylePainterParameters_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002562 RID: 9570 RVA: 0x000B0E4C File Offset: 0x000AF04C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 662584, XrefRangeEnd = 662588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextCoreHandle.NativeMethodInfoPtr_ComputeTextWidth_Public_Virtual_Final_New_Single_TextParams_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002563 RID: 9571 RVA: 0x000B0ED0 File Offset: 0x000AF0D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 662588, XrefRangeEnd = 662592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextCoreHandle.NativeMethodInfoPtr_ComputeTextHeight_Public_Virtual_Final_New_Single_TextParams_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002564 RID: 9572 RVA: 0x000B0F54 File Offset: 0x000AF154
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 662592, XrefRangeEnd = 662596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextCoreHandle.NativeMethodInfoPtr_GetLineHeight_Public_Virtual_Final_New_Single_Int32_TextParams_Single_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002565 RID: 9573 RVA: 0x000B1000 File Offset: 0x000AF200
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 662625, RefRangeEnd = 662626, XrefRangeStart = 662596, XrefRangeEnd = 662625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextCoreHandle.NativeMethodInfoPtr_Update_Public_Virtual_Final_New_TextInfo_TextParams_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TextInfo>(intPtr3) : null;
		}

		// Token: 0x06002566 RID: 9574 RVA: 0x000B108C File Offset: 0x000AF28C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 662653, RefRangeEnd = 662655, XrefRangeStart = 662626, XrefRangeEnd = 662653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdatePreferredValues(MeshGenerationContextUtils.TextParams parms)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(parms));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextCoreHandle.NativeMethodInfoPtr_UpdatePreferredValues_Private_Void_TextParams_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002567 RID: 9575 RVA: 0x000B10F0 File Offset: 0x000AF2F0
		[CallerCount(0)]
		public unsafe static TextOverflowMode GetTextOverflowMode(MeshGenerationContextUtils.TextParams textParams)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(textParams));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextCoreHandle.NativeMethodInfoPtr_GetTextOverflowMode_Private_Static_TextOverflowMode_TextParams_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002568 RID: 9576 RVA: 0x000B1150 File Offset: 0x000AF350
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 662702, RefRangeEnd = 662704, XrefRangeStart = 662655, XrefRangeEnd = 662702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UpdateGenerationSettingsCommon(MeshGenerationContextUtils.TextParams painterParams, TextGenerationSettings settings)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(painterParams));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(settings);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextCoreHandle.NativeMethodInfoPtr_UpdateGenerationSettingsCommon_Private_Static_Void_TextParams_TextGenerationSettings_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002569 RID: 9577 RVA: 0x000B11B8 File Offset: 0x000AF3B8
		[CallerCount(0)]
		public unsafe bool IsElided()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextCoreHandle.NativeMethodInfoPtr_IsElided_Public_Virtual_Final_New_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600256A RID: 9578 RVA: 0x000B1210 File Offset: 0x000AF410
		// Note: this type is marked as 'beforefieldinit'.
		static TextCoreHandle()
		{
			Il2CppClassPointerStore<TextCoreHandle>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "TextCoreHandle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextCoreHandle>.NativeClassPtr);
			TextCoreHandle.NativeFieldInfoPtr_field_Private_Vector2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextCoreHandle>.NativeClassPtr, "<MeasuredSizes>k__BackingField");
			TextCoreHandle.NativeFieldInfoPtr_field_Private_Vector2_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextCoreHandle>.NativeClassPtr, "<RoundedSizes>k__BackingField");
			TextCoreHandle.NativeFieldInfoPtr_m_PreferredSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextCoreHandle>.NativeClassPtr, "m_PreferredSize");
			TextCoreHandle.NativeFieldInfoPtr_m_PreviousGenerationSettingsHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextCoreHandle>.NativeClassPtr, "m_PreviousGenerationSettingsHash");
			TextCoreHandle.NativeFieldInfoPtr_m_CurrentGenerationSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextCoreHandle>.NativeClassPtr, "m_CurrentGenerationSettings");
			TextCoreHandle.NativeFieldInfoPtr_s_LayoutSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextCoreHandle>.NativeClassPtr, "s_LayoutSettings");
			TextCoreHandle.NativeFieldInfoPtr_m_TextInfoMesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextCoreHandle>.NativeClassPtr, "m_TextInfoMesh");
			TextCoreHandle.NativeFieldInfoPtr_s_TextInfoLayout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextCoreHandle>.NativeClassPtr, "s_TextInfoLayout");
			TextCoreHandle.NativeFieldInfoPtr_isDirty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextCoreHandle>.NativeClassPtr, "isDirty");
			TextCoreHandle.NativeMethodInfoPtr_get_MeasuredSizes_Public_Virtual_Final_New_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextCoreHandle>.NativeClassPtr, 100667697);
			TextCoreHandle.NativeMethodInfoPtr_set_MeasuredSizes_Public_Virtual_Final_New_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextCoreHandle>.NativeClassPtr, 100667698);
			TextCoreHandle.NativeMethodInfoPtr_get_RoundedSizes_Public_Virtual_Final_New_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextCoreHandle>.NativeClassPtr, 100667699);
			TextCoreHandle.NativeMethodInfoPtr_set_RoundedSizes_Public_Virtual_Final_New_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextCoreHandle>.NativeClassPtr, 100667700);
			TextCoreHandle.NativeMethodInfoPtr_New_Public_Static_ITextHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextCoreHandle>.NativeClassPtr, 100667701);
			TextCoreHandle.NativeMethodInfoPtr_get_textInfoMesh_Internal_get_TextInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextCoreHandle>.NativeClassPtr, 100667702);
			TextCoreHandle.NativeMethodInfoPtr_get_textInfoLayout_Internal_Static_get_TextInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextCoreHandle>.NativeClassPtr, 100667703);
			TextCoreHandle.NativeMethodInfoPtr_IsLegacy_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextCoreHandle>.NativeClassPtr, 100667704);
			TextCoreHandle.NativeMethodInfoPtr_IsDirty_Public_Boolean_TextParams_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextCoreHandle>.NativeClassPtr, 100667705);
			TextCoreHandle.NativeMethodInfoPtr_GetCursorPosition_Public_Virtual_Final_New_Vector2_CursorPositionStylePainterParameters_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextCoreHandle>.NativeClassPtr, 100667706);
			TextCoreHandle.NativeMethodInfoPtr_ComputeTextWidth_Public_Virtual_Final_New_Single_TextParams_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextCoreHandle>.NativeClassPtr, 100667707);
			TextCoreHandle.NativeMethodInfoPtr_ComputeTextHeight_Public_Virtual_Final_New_Single_TextParams_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextCoreHandle>.NativeClassPtr, 100667708);
			TextCoreHandle.NativeMethodInfoPtr_GetLineHeight_Public_Virtual_Final_New_Single_Int32_TextParams_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextCoreHandle>.NativeClassPtr, 100667709);
			TextCoreHandle.NativeMethodInfoPtr_Update_Public_Virtual_Final_New_TextInfo_TextParams_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextCoreHandle>.NativeClassPtr, 100667710);
			TextCoreHandle.NativeMethodInfoPtr_UpdatePreferredValues_Private_Void_TextParams_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextCoreHandle>.NativeClassPtr, 100667711);
			TextCoreHandle.NativeMethodInfoPtr_GetTextOverflowMode_Private_Static_TextOverflowMode_TextParams_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextCoreHandle>.NativeClassPtr, 100667712);
			TextCoreHandle.NativeMethodInfoPtr_UpdateGenerationSettingsCommon_Private_Static_Void_TextParams_TextGenerationSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextCoreHandle>.NativeClassPtr, 100667713);
			TextCoreHandle.NativeMethodInfoPtr_IsElided_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextCoreHandle>.NativeClassPtr, 100667714);
		}

		// Token: 0x0600256B RID: 9579 RVA: 0x0000679C File Offset: 0x0000499C
		public TextCoreHandle(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600256C RID: 9580 RVA: 0x000B145C File Offset: 0x000AF65C
		public TextCoreHandle()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextCoreHandle>.NativeClassPtr))
		{
		}

		// Token: 0x17000B92 RID: 2962
		// (get) Token: 0x0600256D RID: 9581 RVA: 0x000B1470 File Offset: 0x000AF670
		// (set) Token: 0x0600256E RID: 9582 RVA: 0x000B1498 File Offset: 0x000AF698
		public unsafe Vector2 field_Private_Vector2_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextCoreHandle.NativeFieldInfoPtr_field_Private_Vector2_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextCoreHandle.NativeFieldInfoPtr_field_Private_Vector2_0)) = value;
			}
		}

		// Token: 0x17000B93 RID: 2963
		// (get) Token: 0x0600256F RID: 9583 RVA: 0x000B14BC File Offset: 0x000AF6BC
		// (set) Token: 0x06002570 RID: 9584 RVA: 0x000B14E4 File Offset: 0x000AF6E4
		public unsafe Vector2 field_Private_Vector2_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextCoreHandle.NativeFieldInfoPtr_field_Private_Vector2_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextCoreHandle.NativeFieldInfoPtr_field_Private_Vector2_1)) = value;
			}
		}

		// Token: 0x17000B94 RID: 2964
		// (get) Token: 0x06002571 RID: 9585 RVA: 0x000B1508 File Offset: 0x000AF708
		// (set) Token: 0x06002572 RID: 9586 RVA: 0x000B1530 File Offset: 0x000AF730
		public unsafe Vector2 m_PreferredSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextCoreHandle.NativeFieldInfoPtr_m_PreferredSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextCoreHandle.NativeFieldInfoPtr_m_PreferredSize)) = value;
			}
		}

		// Token: 0x17000B95 RID: 2965
		// (get) Token: 0x06002573 RID: 9587 RVA: 0x000B1554 File Offset: 0x000AF754
		// (set) Token: 0x06002574 RID: 9588 RVA: 0x000B157C File Offset: 0x000AF77C
		public unsafe int m_PreviousGenerationSettingsHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextCoreHandle.NativeFieldInfoPtr_m_PreviousGenerationSettingsHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextCoreHandle.NativeFieldInfoPtr_m_PreviousGenerationSettingsHash)) = value;
			}
		}

		// Token: 0x17000B96 RID: 2966
		// (get) Token: 0x06002575 RID: 9589 RVA: 0x000B15A0 File Offset: 0x000AF7A0
		// (set) Token: 0x06002576 RID: 9590 RVA: 0x000B15D4 File Offset: 0x000AF7D4
		public unsafe TextGenerationSettings m_CurrentGenerationSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextCoreHandle.NativeFieldInfoPtr_m_CurrentGenerationSettings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextGenerationSettings>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextCoreHandle.NativeFieldInfoPtr_m_CurrentGenerationSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B97 RID: 2967
		// (get) Token: 0x06002577 RID: 9591 RVA: 0x000B15FC File Offset: 0x000AF7FC
		// (set) Token: 0x06002578 RID: 9592 RVA: 0x000B1627 File Offset: 0x000AF827
		public unsafe static TextGenerationSettings s_LayoutSettings
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextCoreHandle.NativeFieldInfoPtr_s_LayoutSettings, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextGenerationSettings>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextCoreHandle.NativeFieldInfoPtr_s_LayoutSettings, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B98 RID: 2968
		// (get) Token: 0x06002579 RID: 9593 RVA: 0x000B163C File Offset: 0x000AF83C
		// (set) Token: 0x0600257A RID: 9594 RVA: 0x000B1670 File Offset: 0x000AF870
		public unsafe TextInfo m_TextInfoMesh
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextCoreHandle.NativeFieldInfoPtr_m_TextInfoMesh);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextCoreHandle.NativeFieldInfoPtr_m_TextInfoMesh), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B99 RID: 2969
		// (get) Token: 0x0600257B RID: 9595 RVA: 0x000B1698 File Offset: 0x000AF898
		// (set) Token: 0x0600257C RID: 9596 RVA: 0x000B16C3 File Offset: 0x000AF8C3
		public unsafe static TextInfo s_TextInfoLayout
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextCoreHandle.NativeFieldInfoPtr_s_TextInfoLayout, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextCoreHandle.NativeFieldInfoPtr_s_TextInfoLayout, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B9A RID: 2970
		// (get) Token: 0x0600257D RID: 9597 RVA: 0x000B16D8 File Offset: 0x000AF8D8
		// (set) Token: 0x0600257E RID: 9598 RVA: 0x000B1700 File Offset: 0x000AF900
		public unsafe bool isDirty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextCoreHandle.NativeFieldInfoPtr_isDirty);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextCoreHandle.NativeFieldInfoPtr_isDirty)) = value;
			}
		}

		// Token: 0x0600257F RID: 9599 RVA: 0x000B1724 File Offset: 0x000AF924
		public bool IsTextInfoAllocated()
		{
			return this.m_TextInfoMesh != null;
		}

		// Token: 0x06002580 RID: 9600 RVA: 0x000B173F File Offset: 0x000AF93F
		public void SetDirty()
		{
			this.isDirty = true;
		}

		// Token: 0x06002581 RID: 9601 RVA: 0x000B174C File Offset: 0x000AF94C
		public int VerticesCount(MeshGenerationContextUtils.TextParams parms, float pixelPerPoint)
		{
			this.Update(parms, pixelPerPoint);
			int num = 0;
			Il2CppReferenceArray<MeshInfo> meshInfo = this.textInfoMesh.meshInfo;
			for (int i = 0; i < meshInfo.Length; i++)
			{
				MeshInfo meshInfo2 = meshInfo[i];
				num += meshInfo2.vertexCount;
			}
			return num;
		}

		// Token: 0x06002582 RID: 9602 RVA: 0x000B1798 File Offset: 0x000AF998
		public ITextHandle UnityEngine.UIElements.ITextHandle.New()
		{
			return TextCoreHandle.New();
		}

		// Token: 0x04001A57 RID: 6743
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector2_0;

		// Token: 0x04001A58 RID: 6744
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector2_1;

		// Token: 0x04001A59 RID: 6745
		private static readonly IntPtr NativeFieldInfoPtr_m_PreferredSize;

		// Token: 0x04001A5A RID: 6746
		private static readonly IntPtr NativeFieldInfoPtr_m_PreviousGenerationSettingsHash;

		// Token: 0x04001A5B RID: 6747
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentGenerationSettings;

		// Token: 0x04001A5C RID: 6748
		private static readonly IntPtr NativeFieldInfoPtr_s_LayoutSettings;

		// Token: 0x04001A5D RID: 6749
		private static readonly IntPtr NativeFieldInfoPtr_m_TextInfoMesh;

		// Token: 0x04001A5E RID: 6750
		private static readonly IntPtr NativeFieldInfoPtr_s_TextInfoLayout;

		// Token: 0x04001A5F RID: 6751
		private static readonly IntPtr NativeFieldInfoPtr_isDirty;

		// Token: 0x04001A60 RID: 6752
		private static readonly IntPtr NativeMethodInfoPtr_get_MeasuredSizes_Public_Virtual_Final_New_get_Vector2_0;

		// Token: 0x04001A61 RID: 6753
		private static readonly IntPtr NativeMethodInfoPtr_set_MeasuredSizes_Public_Virtual_Final_New_set_Void_Vector2_0;

		// Token: 0x04001A62 RID: 6754
		private static readonly IntPtr NativeMethodInfoPtr_get_RoundedSizes_Public_Virtual_Final_New_get_Vector2_0;

		// Token: 0x04001A63 RID: 6755
		private static readonly IntPtr NativeMethodInfoPtr_set_RoundedSizes_Public_Virtual_Final_New_set_Void_Vector2_0;

		// Token: 0x04001A64 RID: 6756
		private static readonly IntPtr NativeMethodInfoPtr_New_Public_Static_ITextHandle_0;

		// Token: 0x04001A65 RID: 6757
		private static readonly IntPtr NativeMethodInfoPtr_get_textInfoMesh_Internal_get_TextInfo_0;

		// Token: 0x04001A66 RID: 6758
		private static readonly IntPtr NativeMethodInfoPtr_get_textInfoLayout_Internal_Static_get_TextInfo_0;

		// Token: 0x04001A67 RID: 6759
		private static readonly IntPtr NativeMethodInfoPtr_IsLegacy_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x04001A68 RID: 6760
		private static readonly IntPtr NativeMethodInfoPtr_IsDirty_Public_Boolean_TextParams_0;

		// Token: 0x04001A69 RID: 6761
		private static readonly IntPtr NativeMethodInfoPtr_GetCursorPosition_Public_Virtual_Final_New_Vector2_CursorPositionStylePainterParameters_Single_0;

		// Token: 0x04001A6A RID: 6762
		private static readonly IntPtr NativeMethodInfoPtr_ComputeTextWidth_Public_Virtual_Final_New_Single_TextParams_Single_0;

		// Token: 0x04001A6B RID: 6763
		private static readonly IntPtr NativeMethodInfoPtr_ComputeTextHeight_Public_Virtual_Final_New_Single_TextParams_Single_0;

		// Token: 0x04001A6C RID: 6764
		private static readonly IntPtr NativeMethodInfoPtr_GetLineHeight_Public_Virtual_Final_New_Single_Int32_TextParams_Single_Single_0;

		// Token: 0x04001A6D RID: 6765
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Virtual_Final_New_TextInfo_TextParams_Single_0;

		// Token: 0x04001A6E RID: 6766
		private static readonly IntPtr NativeMethodInfoPtr_UpdatePreferredValues_Private_Void_TextParams_0;

		// Token: 0x04001A6F RID: 6767
		private static readonly IntPtr NativeMethodInfoPtr_GetTextOverflowMode_Private_Static_TextOverflowMode_TextParams_0;

		// Token: 0x04001A70 RID: 6768
		private static readonly IntPtr NativeMethodInfoPtr_UpdateGenerationSettingsCommon_Private_Static_Void_TextParams_TextGenerationSettings_0;

		// Token: 0x04001A71 RID: 6769
		private static readonly IntPtr NativeMethodInfoPtr_IsElided_Public_Virtual_Final_New_Boolean_0;
	}
}

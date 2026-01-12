using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine.TextCore.Text;

namespace UnityEngine.UIElements
{
	// Token: 0x020002B5 RID: 693
	public class ITextHandle : Il2CppObjectBase
	{
		// Token: 0x0600254D RID: 9549 RVA: 0x000B0570 File Offset: 0x000AE770
		[CallerCount(0)]
		public unsafe virtual Vector2 GetCursorPosition(CursorPositionStylePainterParameters parms, float scaling)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITextHandle.NativeMethodInfoPtr_GetCursorPosition_Public_Abstract_Virtual_New_Vector2_CursorPositionStylePainterParameters_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600254E RID: 9550 RVA: 0x000B05FC File Offset: 0x000AE7FC
		[CallerCount(0)]
		public unsafe virtual float ComputeTextWidth(MeshGenerationContextUtils.TextParams parms, float scaling)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITextHandle.NativeMethodInfoPtr_ComputeTextWidth_Public_Abstract_Virtual_New_Single_TextParams_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600254F RID: 9551 RVA: 0x000B0688 File Offset: 0x000AE888
		[CallerCount(0)]
		public unsafe virtual float ComputeTextHeight(MeshGenerationContextUtils.TextParams parms, float scaling)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITextHandle.NativeMethodInfoPtr_ComputeTextHeight_Public_Abstract_Virtual_New_Single_TextParams_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002550 RID: 9552 RVA: 0x000B0714 File Offset: 0x000AE914
		[CallerCount(0)]
		public unsafe virtual float GetLineHeight(int characterIndex, MeshGenerationContextUtils.TextParams textParams, float textScaling, float pixelPerPoint)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITextHandle.NativeMethodInfoPtr_GetLineHeight_Public_Abstract_Virtual_New_Single_Int32_TextParams_Single_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002551 RID: 9553 RVA: 0x000B07C4 File Offset: 0x000AE9C4
		[CallerCount(0)]
		public unsafe virtual TextInfo Update(MeshGenerationContextUtils.TextParams parms, float pixelsPerPoint)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITextHandle.NativeMethodInfoPtr_Update_Public_Abstract_Virtual_New_TextInfo_TextParams_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TextInfo>(intPtr3) : null;
		}

		// Token: 0x06002552 RID: 9554 RVA: 0x000B0854 File Offset: 0x000AEA54
		[CallerCount(0)]
		public unsafe virtual bool IsLegacy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITextHandle.NativeMethodInfoPtr_IsLegacy_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002553 RID: 9555 RVA: 0x000B08B0 File Offset: 0x000AEAB0
		[CallerCount(0)]
		public unsafe virtual bool IsElided()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITextHandle.NativeMethodInfoPtr_IsElided_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000B90 RID: 2960
		// (set) Token: 0x06002554 RID: 9556 RVA: 0x000B090C File Offset: 0x000AEB0C
		public unsafe virtual Vector2 MeasuredSizes
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITextHandle.NativeMethodInfoPtr_set_MeasuredSizes_Public_Abstract_Virtual_New_set_Void_Vector2_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B91 RID: 2961
		// (set) Token: 0x06002555 RID: 9557 RVA: 0x000B096C File Offset: 0x000AEB6C
		public unsafe virtual Vector2 RoundedSizes
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITextHandle.NativeMethodInfoPtr_set_RoundedSizes_Public_Abstract_Virtual_New_set_Void_Vector2_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002556 RID: 9558 RVA: 0x000B09CC File Offset: 0x000AEBCC
		// Note: this type is marked as 'beforefieldinit'.
		static ITextHandle()
		{
			Il2CppClassPointerStore<ITextHandle>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "ITextHandle");
			ITextHandle.NativeMethodInfoPtr_GetCursorPosition_Public_Abstract_Virtual_New_Vector2_CursorPositionStylePainterParameters_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITextHandle>.NativeClassPtr, 100667688);
			ITextHandle.NativeMethodInfoPtr_ComputeTextWidth_Public_Abstract_Virtual_New_Single_TextParams_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITextHandle>.NativeClassPtr, 100667689);
			ITextHandle.NativeMethodInfoPtr_ComputeTextHeight_Public_Abstract_Virtual_New_Single_TextParams_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITextHandle>.NativeClassPtr, 100667690);
			ITextHandle.NativeMethodInfoPtr_GetLineHeight_Public_Abstract_Virtual_New_Single_Int32_TextParams_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITextHandle>.NativeClassPtr, 100667691);
			ITextHandle.NativeMethodInfoPtr_Update_Public_Abstract_Virtual_New_TextInfo_TextParams_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITextHandle>.NativeClassPtr, 100667692);
			ITextHandle.NativeMethodInfoPtr_IsLegacy_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITextHandle>.NativeClassPtr, 100667693);
			ITextHandle.NativeMethodInfoPtr_IsElided_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITextHandle>.NativeClassPtr, 100667694);
			ITextHandle.NativeMethodInfoPtr_set_MeasuredSizes_Public_Abstract_Virtual_New_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITextHandle>.NativeClassPtr, 100667695);
			ITextHandle.NativeMethodInfoPtr_set_RoundedSizes_Public_Abstract_Virtual_New_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITextHandle>.NativeClassPtr, 100667696);
		}

		// Token: 0x06002557 RID: 9559 RVA: 0x000069D2 File Offset: 0x00004BD2
		public ITextHandle(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001A4E RID: 6734
		private static readonly IntPtr NativeMethodInfoPtr_GetCursorPosition_Public_Abstract_Virtual_New_Vector2_CursorPositionStylePainterParameters_Single_0;

		// Token: 0x04001A4F RID: 6735
		private static readonly IntPtr NativeMethodInfoPtr_ComputeTextWidth_Public_Abstract_Virtual_New_Single_TextParams_Single_0;

		// Token: 0x04001A50 RID: 6736
		private static readonly IntPtr NativeMethodInfoPtr_ComputeTextHeight_Public_Abstract_Virtual_New_Single_TextParams_Single_0;

		// Token: 0x04001A51 RID: 6737
		private static readonly IntPtr NativeMethodInfoPtr_GetLineHeight_Public_Abstract_Virtual_New_Single_Int32_TextParams_Single_Single_0;

		// Token: 0x04001A52 RID: 6738
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Abstract_Virtual_New_TextInfo_TextParams_Single_0;

		// Token: 0x04001A53 RID: 6739
		private static readonly IntPtr NativeMethodInfoPtr_IsLegacy_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x04001A54 RID: 6740
		private static readonly IntPtr NativeMethodInfoPtr_IsElided_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x04001A55 RID: 6741
		private static readonly IntPtr NativeMethodInfoPtr_set_MeasuredSizes_Public_Abstract_Virtual_New_set_Void_Vector2_0;

		// Token: 0x04001A56 RID: 6742
		private static readonly IntPtr NativeMethodInfoPtr_set_RoundedSizes_Public_Abstract_Virtual_New_set_Void_Vector2_0;
	}
}

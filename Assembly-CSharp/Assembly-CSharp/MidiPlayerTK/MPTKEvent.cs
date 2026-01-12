using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace MidiPlayerTK
{
	// Token: 0x02000294 RID: 660
	public class MPTKEvent : Object
	{
		// Token: 0x06007766 RID: 30566 RVA: 0x0027AEB8 File Offset: 0x002790B8
		[CallerCount(107)]
		[CachedScanResults(RefRangeStart = 276925, RefRangeEnd = 277032, XrefRangeStart = 276924, XrefRangeEnd = 276925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MPTKEvent.NativeMethodInfoPtr_Clone_Public_Virtual_New_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x170017AF RID: 6063
		// (get) Token: 0x06007767 RID: 30567 RVA: 0x0027AF1C File Offset: 0x0027911C
		public unsafe long durationTicks
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 277032, XrefRangeEnd = 277038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKEvent.NativeMethodInfoPtr_get_durationTicks_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170017B0 RID: 6064
		// (get) Token: 0x06007768 RID: 30568 RVA: 0x0027AF6C File Offset: 0x0027916C
		public unsafe long DurationTicks
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 277038, XrefRangeEnd = 277044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKEvent.NativeMethodInfoPtr_get_DurationTicks_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170017B1 RID: 6065
		// (get) Token: 0x06007769 RID: 30569 RVA: 0x0027AFBC File Offset: 0x002791BC
		public unsafe bool IsOver
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 277044, XrefRangeEnd = 277054, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKEvent.NativeMethodInfoPtr_get_IsOver_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600776A RID: 30570 RVA: 0x0027B00C File Offset: 0x0027920C
		[CallerCount(34)]
		[CachedScanResults(RefRangeStart = 277060, RefRangeEnd = 277094, XrefRangeStart = 277054, XrefRangeEnd = 277060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MPTKEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170017B2 RID: 6066
		// (get) Token: 0x0600776B RID: 30571 RVA: 0x0027B058 File Offset: 0x00279258
		public unsafe long MPTK_LatenceTime
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 277094, XrefRangeEnd = 277099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKEvent.NativeMethodInfoPtr_get_MPTK_LatenceTime_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170017B3 RID: 6067
		// (get) Token: 0x0600776C RID: 30572 RVA: 0x0027B0A8 File Offset: 0x002792A8
		public unsafe long MPTK_LatenceTimeMillis
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 277099, XrefRangeEnd = 277104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKEvent.NativeMethodInfoPtr_get_MPTK_LatenceTimeMillis_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600776D RID: 30573 RVA: 0x0027B0F8 File Offset: 0x002792F8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 277105, RefRangeEnd = 277107, XrefRangeStart = 277104, XrefRangeEnd = 277105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MPTKEvent(ulong data)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref data;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKEvent.NativeMethodInfoPtr__ctor_Public_Void_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600776E RID: 30574 RVA: 0x0027B158 File Offset: 0x00279358
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 277107, RefRangeEnd = 277108, XrefRangeStart = 277107, XrefRangeEnd = 277107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ulong ToData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKEvent.NativeMethodInfoPtr_ToData_Public_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600776F RID: 30575 RVA: 0x0027B1A8 File Offset: 0x002793A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 277108, XrefRangeEnd = 277258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MPTKEvent.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06007770 RID: 30576 RVA: 0x0027B200 File Offset: 0x00279400
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 277258, XrefRangeEnd = 277306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MTPK_ModifySynthParameter(fluid_gen_type genType, float value, MPTKModeGeneratorChange mode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref genType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKEvent.NativeMethodInfoPtr_MTPK_ModifySynthParameter_Public_Boolean_fluid_gen_type_Single_MPTKModeGeneratorChange_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06007771 RID: 30577 RVA: 0x0027B288 File Offset: 0x00279488
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 277306, XrefRangeEnd = 277326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MTPK_StopEvent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKEvent.NativeMethodInfoPtr_MTPK_StopEvent_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06007772 RID: 30578 RVA: 0x0027B2CC File Offset: 0x002794CC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 277344, RefRangeEnd = 277347, XrefRangeStart = 277326, XrefRangeEnd = 277344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ConvertIdToIndex(fluid_gen_type genType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref genType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKEvent.NativeMethodInfoPtr_ConvertIdToIndex_Private_Static_Int32_fluid_gen_type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06007773 RID: 30579 RVA: 0x0027B320 File Offset: 0x00279520
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 277347, XrefRangeEnd = 277358, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float MTPK_GetSynthParameterDefaultValue(fluid_gen_type genType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref genType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKEvent.NativeMethodInfoPtr_MTPK_GetSynthParameterDefaultValue_Public_Single_fluid_gen_type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06007774 RID: 30580 RVA: 0x0027B384 File Offset: 0x00279584
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 277358, XrefRangeEnd = 277373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string MTPK_GetSynthParameterLabel(fluid_gen_type genType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref genType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKEvent.NativeMethodInfoPtr_MTPK_GetSynthParameterLabel_Public_Static_String_fluid_gen_type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06007775 RID: 30581 RVA: 0x0027B3D4 File Offset: 0x002795D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 277373, XrefRangeEnd = 277376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<MPTKListItem> MTPK_GetSynthParameterListGenerator()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKEvent.NativeMethodInfoPtr_MTPK_GetSynthParameterListGenerator_Public_Static_List_1_MPTKListItem_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<MPTKListItem>>(intPtr3) : null;
		}

		// Token: 0x06007776 RID: 30582 RVA: 0x0027B41C File Offset: 0x0027961C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 277376, XrefRangeEnd = 277377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MTPK_ClearSynthParameter()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKEvent.NativeMethodInfoPtr_MTPK_ClearSynthParameter_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06007777 RID: 30583 RVA: 0x0027B460 File Offset: 0x00279660
		// Note: this type is marked as 'beforefieldinit'.
		static MPTKEvent()
		{
			Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "MPTKEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr);
			MPTKEvent.NativeFieldInfoPtr_Track = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr, "Track");
			MPTKEvent.NativeFieldInfoPtr_Tick = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr, "Tick");
			MPTKEvent.NativeFieldInfoPtr_Index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr, "Index");
			MPTKEvent.NativeFieldInfoPtr_CreateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr, "CreateTime");
			MPTKEvent.NativeFieldInfoPtr_RealTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr, "RealTime");
			MPTKEvent.NativeFieldInfoPtr_Command = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr, "Command");
			MPTKEvent.NativeFieldInfoPtr_Controller = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr, "Controller");
			MPTKEvent.NativeFieldInfoPtr_Meta = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr, "Meta");
			MPTKEvent.NativeFieldInfoPtr_Info = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr, "Info");
			MPTKEvent.NativeFieldInfoPtr_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr, "Value");
			MPTKEvent.NativeFieldInfoPtr_Channel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr, "Channel");
			MPTKEvent.NativeFieldInfoPtr_Velocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr, "Velocity");
			MPTKEvent.NativeFieldInfoPtr_Duration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr, "Duration");
			MPTKEvent.NativeFieldInfoPtr_Delay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr, "Delay");
			MPTKEvent.NativeFieldInfoPtr_Length = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr, "Length");
			MPTKEvent.NativeFieldInfoPtr_Source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr, "Source");
			MPTKEvent.NativeFieldInfoPtr_IdSession = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr, "IdSession");
			MPTKEvent.NativeFieldInfoPtr_Tag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr, "Tag");
			MPTKEvent.NativeFieldInfoPtr_Voices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr, "Voices");
			MPTKEvent.NativeFieldInfoPtr_GensModifier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr, "GensModifier");
			MPTKEvent.NativeMethodInfoPtr_Clone_Public_Virtual_New_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr, 100682111);
			MPTKEvent.NativeMethodInfoPtr_get_durationTicks_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr, 100682112);
			MPTKEvent.NativeMethodInfoPtr_get_DurationTicks_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr, 100682113);
			MPTKEvent.NativeMethodInfoPtr_get_IsOver_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr, 100682114);
			MPTKEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr, 100682115);
			MPTKEvent.NativeMethodInfoPtr_get_MPTK_LatenceTime_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr, 100682116);
			MPTKEvent.NativeMethodInfoPtr_get_MPTK_LatenceTimeMillis_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr, 100682117);
			MPTKEvent.NativeMethodInfoPtr__ctor_Public_Void_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr, 100682118);
			MPTKEvent.NativeMethodInfoPtr_ToData_Public_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr, 100682119);
			MPTKEvent.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr, 100682120);
			MPTKEvent.NativeMethodInfoPtr_MTPK_ModifySynthParameter_Public_Boolean_fluid_gen_type_Single_MPTKModeGeneratorChange_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr, 100682121);
			MPTKEvent.NativeMethodInfoPtr_MTPK_StopEvent_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr, 100682122);
			MPTKEvent.NativeMethodInfoPtr_ConvertIdToIndex_Private_Static_Int32_fluid_gen_type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr, 100682123);
			MPTKEvent.NativeMethodInfoPtr_MTPK_GetSynthParameterDefaultValue_Public_Single_fluid_gen_type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr, 100682124);
			MPTKEvent.NativeMethodInfoPtr_MTPK_GetSynthParameterLabel_Public_Static_String_fluid_gen_type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr, 100682125);
			MPTKEvent.NativeMethodInfoPtr_MTPK_GetSynthParameterListGenerator_Public_Static_List_1_MPTKListItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr, 100682126);
			MPTKEvent.NativeMethodInfoPtr_MTPK_ClearSynthParameter_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKEvent>.NativeClassPtr, 100682127);
		}

		// Token: 0x06007778 RID: 30584 RVA: 0x00003C40 File Offset: 0x00001E40
		public MPTKEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700179B RID: 6043
		// (get) Token: 0x06007779 RID: 30585 RVA: 0x0027B774 File Offset: 0x00279974
		// (set) Token: 0x0600777A RID: 30586 RVA: 0x0027B79C File Offset: 0x0027999C
		public unsafe long Track
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKEvent.NativeFieldInfoPtr_Track);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKEvent.NativeFieldInfoPtr_Track)) = value;
			}
		}

		// Token: 0x1700179C RID: 6044
		// (get) Token: 0x0600777B RID: 30587 RVA: 0x0027B7C0 File Offset: 0x002799C0
		// (set) Token: 0x0600777C RID: 30588 RVA: 0x0027B7E8 File Offset: 0x002799E8
		public unsafe long Tick
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKEvent.NativeFieldInfoPtr_Tick);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKEvent.NativeFieldInfoPtr_Tick)) = value;
			}
		}

		// Token: 0x1700179D RID: 6045
		// (get) Token: 0x0600777D RID: 30589 RVA: 0x0027B80C File Offset: 0x00279A0C
		// (set) Token: 0x0600777E RID: 30590 RVA: 0x0027B834 File Offset: 0x00279A34
		public unsafe int Index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKEvent.NativeFieldInfoPtr_Index);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKEvent.NativeFieldInfoPtr_Index)) = value;
			}
		}

		// Token: 0x1700179E RID: 6046
		// (get) Token: 0x0600777F RID: 30591 RVA: 0x0027B858 File Offset: 0x00279A58
		// (set) Token: 0x06007780 RID: 30592 RVA: 0x0027B880 File Offset: 0x00279A80
		public unsafe long CreateTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKEvent.NativeFieldInfoPtr_CreateTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKEvent.NativeFieldInfoPtr_CreateTime)) = value;
			}
		}

		// Token: 0x1700179F RID: 6047
		// (get) Token: 0x06007781 RID: 30593 RVA: 0x0027B8A4 File Offset: 0x00279AA4
		// (set) Token: 0x06007782 RID: 30594 RVA: 0x0027B8CC File Offset: 0x00279ACC
		public unsafe float RealTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKEvent.NativeFieldInfoPtr_RealTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKEvent.NativeFieldInfoPtr_RealTime)) = value;
			}
		}

		// Token: 0x170017A0 RID: 6048
		// (get) Token: 0x06007783 RID: 30595 RVA: 0x0027B8F0 File Offset: 0x00279AF0
		// (set) Token: 0x06007784 RID: 30596 RVA: 0x0027B918 File Offset: 0x00279B18
		public unsafe MPTKCommand Command
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKEvent.NativeFieldInfoPtr_Command);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKEvent.NativeFieldInfoPtr_Command)) = value;
			}
		}

		// Token: 0x170017A1 RID: 6049
		// (get) Token: 0x06007785 RID: 30597 RVA: 0x0027B93C File Offset: 0x00279B3C
		// (set) Token: 0x06007786 RID: 30598 RVA: 0x0027B964 File Offset: 0x00279B64
		public unsafe MPTKController Controller
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKEvent.NativeFieldInfoPtr_Controller);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKEvent.NativeFieldInfoPtr_Controller)) = value;
			}
		}

		// Token: 0x170017A2 RID: 6050
		// (get) Token: 0x06007787 RID: 30599 RVA: 0x0027B988 File Offset: 0x00279B88
		// (set) Token: 0x06007788 RID: 30600 RVA: 0x0027B9B0 File Offset: 0x00279BB0
		public unsafe MPTKMeta Meta
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKEvent.NativeFieldInfoPtr_Meta);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKEvent.NativeFieldInfoPtr_Meta)) = value;
			}
		}

		// Token: 0x170017A3 RID: 6051
		// (get) Token: 0x06007789 RID: 30601 RVA: 0x0027B9D4 File Offset: 0x00279BD4
		// (set) Token: 0x0600778A RID: 30602 RVA: 0x0027B9FD File Offset: 0x00279BFD
		public unsafe string Info
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKEvent.NativeFieldInfoPtr_Info);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKEvent.NativeFieldInfoPtr_Info), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170017A4 RID: 6052
		// (get) Token: 0x0600778B RID: 30603 RVA: 0x0027BA24 File Offset: 0x00279C24
		// (set) Token: 0x0600778C RID: 30604 RVA: 0x0027BA4C File Offset: 0x00279C4C
		public unsafe int Value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKEvent.NativeFieldInfoPtr_Value);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKEvent.NativeFieldInfoPtr_Value)) = value;
			}
		}

		// Token: 0x170017A5 RID: 6053
		// (get) Token: 0x0600778D RID: 30605 RVA: 0x0027BA70 File Offset: 0x00279C70
		// (set) Token: 0x0600778E RID: 30606 RVA: 0x0027BA98 File Offset: 0x00279C98
		public unsafe int Channel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKEvent.NativeFieldInfoPtr_Channel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKEvent.NativeFieldInfoPtr_Channel)) = value;
			}
		}

		// Token: 0x170017A6 RID: 6054
		// (get) Token: 0x0600778F RID: 30607 RVA: 0x0027BABC File Offset: 0x00279CBC
		// (set) Token: 0x06007790 RID: 30608 RVA: 0x0027BAE4 File Offset: 0x00279CE4
		public unsafe int Velocity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKEvent.NativeFieldInfoPtr_Velocity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKEvent.NativeFieldInfoPtr_Velocity)) = value;
			}
		}

		// Token: 0x170017A7 RID: 6055
		// (get) Token: 0x06007791 RID: 30609 RVA: 0x0027BB08 File Offset: 0x00279D08
		// (set) Token: 0x06007792 RID: 30610 RVA: 0x0027BB30 File Offset: 0x00279D30
		public unsafe long Duration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKEvent.NativeFieldInfoPtr_Duration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKEvent.NativeFieldInfoPtr_Duration)) = value;
			}
		}

		// Token: 0x170017A8 RID: 6056
		// (get) Token: 0x06007793 RID: 30611 RVA: 0x0027BB54 File Offset: 0x00279D54
		// (set) Token: 0x06007794 RID: 30612 RVA: 0x0027BB7C File Offset: 0x00279D7C
		public unsafe long Delay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKEvent.NativeFieldInfoPtr_Delay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKEvent.NativeFieldInfoPtr_Delay)) = value;
			}
		}

		// Token: 0x170017A9 RID: 6057
		// (get) Token: 0x06007795 RID: 30613 RVA: 0x0027BBA0 File Offset: 0x00279DA0
		// (set) Token: 0x06007796 RID: 30614 RVA: 0x0027BBC8 File Offset: 0x00279DC8
		public unsafe int Length
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKEvent.NativeFieldInfoPtr_Length);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKEvent.NativeFieldInfoPtr_Length)) = value;
			}
		}

		// Token: 0x170017AA RID: 6058
		// (get) Token: 0x06007797 RID: 30615 RVA: 0x0027BBEC File Offset: 0x00279DEC
		// (set) Token: 0x06007798 RID: 30616 RVA: 0x0027BC14 File Offset: 0x00279E14
		public unsafe uint Source
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKEvent.NativeFieldInfoPtr_Source);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKEvent.NativeFieldInfoPtr_Source)) = value;
			}
		}

		// Token: 0x170017AB RID: 6059
		// (get) Token: 0x06007799 RID: 30617 RVA: 0x0027BC38 File Offset: 0x00279E38
		// (set) Token: 0x0600779A RID: 30618 RVA: 0x0027BC60 File Offset: 0x00279E60
		public unsafe int IdSession
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKEvent.NativeFieldInfoPtr_IdSession);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKEvent.NativeFieldInfoPtr_IdSession)) = value;
			}
		}

		// Token: 0x170017AC RID: 6060
		// (get) Token: 0x0600779B RID: 30619 RVA: 0x0027BC84 File Offset: 0x00279E84
		// (set) Token: 0x0600779C RID: 30620 RVA: 0x0027BCB8 File Offset: 0x00279EB8
		public unsafe Object Tag
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKEvent.NativeFieldInfoPtr_Tag);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKEvent.NativeFieldInfoPtr_Tag), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170017AD RID: 6061
		// (get) Token: 0x0600779D RID: 30621 RVA: 0x0027BCE0 File Offset: 0x00279EE0
		// (set) Token: 0x0600779E RID: 30622 RVA: 0x0027BD14 File Offset: 0x00279F14
		public unsafe List<fluid_voice> Voices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKEvent.NativeFieldInfoPtr_Voices);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<fluid_voice>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKEvent.NativeFieldInfoPtr_Voices), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170017AE RID: 6062
		// (get) Token: 0x0600779F RID: 30623 RVA: 0x0027BD3C File Offset: 0x00279F3C
		// (set) Token: 0x060077A0 RID: 30624 RVA: 0x0027BD70 File Offset: 0x00279F70
		public unsafe Il2CppReferenceArray<GenModifier> GensModifier
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKEvent.NativeFieldInfoPtr_GensModifier);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GenModifier>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKEvent.NativeFieldInfoPtr_GensModifier), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400607F RID: 24703
		private static readonly IntPtr NativeFieldInfoPtr_Track;

		// Token: 0x04006080 RID: 24704
		private static readonly IntPtr NativeFieldInfoPtr_Tick;

		// Token: 0x04006081 RID: 24705
		private static readonly IntPtr NativeFieldInfoPtr_Index;

		// Token: 0x04006082 RID: 24706
		private static readonly IntPtr NativeFieldInfoPtr_CreateTime;

		// Token: 0x04006083 RID: 24707
		private static readonly IntPtr NativeFieldInfoPtr_RealTime;

		// Token: 0x04006084 RID: 24708
		private static readonly IntPtr NativeFieldInfoPtr_Command;

		// Token: 0x04006085 RID: 24709
		private static readonly IntPtr NativeFieldInfoPtr_Controller;

		// Token: 0x04006086 RID: 24710
		private static readonly IntPtr NativeFieldInfoPtr_Meta;

		// Token: 0x04006087 RID: 24711
		private static readonly IntPtr NativeFieldInfoPtr_Info;

		// Token: 0x04006088 RID: 24712
		private static readonly IntPtr NativeFieldInfoPtr_Value;

		// Token: 0x04006089 RID: 24713
		private static readonly IntPtr NativeFieldInfoPtr_Channel;

		// Token: 0x0400608A RID: 24714
		private static readonly IntPtr NativeFieldInfoPtr_Velocity;

		// Token: 0x0400608B RID: 24715
		private static readonly IntPtr NativeFieldInfoPtr_Duration;

		// Token: 0x0400608C RID: 24716
		private static readonly IntPtr NativeFieldInfoPtr_Delay;

		// Token: 0x0400608D RID: 24717
		private static readonly IntPtr NativeFieldInfoPtr_Length;

		// Token: 0x0400608E RID: 24718
		private static readonly IntPtr NativeFieldInfoPtr_Source;

		// Token: 0x0400608F RID: 24719
		private static readonly IntPtr NativeFieldInfoPtr_IdSession;

		// Token: 0x04006090 RID: 24720
		private static readonly IntPtr NativeFieldInfoPtr_Tag;

		// Token: 0x04006091 RID: 24721
		private static readonly IntPtr NativeFieldInfoPtr_Voices;

		// Token: 0x04006092 RID: 24722
		private static readonly IntPtr NativeFieldInfoPtr_GensModifier;

		// Token: 0x04006093 RID: 24723
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_Virtual_New_Object_0;

		// Token: 0x04006094 RID: 24724
		private static readonly IntPtr NativeMethodInfoPtr_get_durationTicks_Public_get_Int64_0;

		// Token: 0x04006095 RID: 24725
		private static readonly IntPtr NativeMethodInfoPtr_get_DurationTicks_Public_get_Int64_0;

		// Token: 0x04006096 RID: 24726
		private static readonly IntPtr NativeMethodInfoPtr_get_IsOver_Public_get_Boolean_0;

		// Token: 0x04006097 RID: 24727
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04006098 RID: 24728
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_LatenceTime_Public_get_Int64_0;

		// Token: 0x04006099 RID: 24729
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_LatenceTimeMillis_Public_get_Int64_0;

		// Token: 0x0400609A RID: 24730
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_UInt64_0;

		// Token: 0x0400609B RID: 24731
		private static readonly IntPtr NativeMethodInfoPtr_ToData_Public_UInt64_0;

		// Token: 0x0400609C RID: 24732
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x0400609D RID: 24733
		private static readonly IntPtr NativeMethodInfoPtr_MTPK_ModifySynthParameter_Public_Boolean_fluid_gen_type_Single_MPTKModeGeneratorChange_0;

		// Token: 0x0400609E RID: 24734
		private static readonly IntPtr NativeMethodInfoPtr_MTPK_StopEvent_Public_Void_0;

		// Token: 0x0400609F RID: 24735
		private static readonly IntPtr NativeMethodInfoPtr_ConvertIdToIndex_Private_Static_Int32_fluid_gen_type_0;

		// Token: 0x040060A0 RID: 24736
		private static readonly IntPtr NativeMethodInfoPtr_MTPK_GetSynthParameterDefaultValue_Public_Single_fluid_gen_type_0;

		// Token: 0x040060A1 RID: 24737
		private static readonly IntPtr NativeMethodInfoPtr_MTPK_GetSynthParameterLabel_Public_Static_String_fluid_gen_type_0;

		// Token: 0x040060A2 RID: 24738
		private static readonly IntPtr NativeMethodInfoPtr_MTPK_GetSynthParameterListGenerator_Public_Static_List_1_MPTKListItem_0;

		// Token: 0x040060A3 RID: 24739
		private static readonly IntPtr NativeMethodInfoPtr_MTPK_ClearSynthParameter_Public_Void_0;

		// Token: 0x02000295 RID: 661
		public enum EnumLength
		{
			// Token: 0x040060A5 RID: 24741
			Whole,
			// Token: 0x040060A6 RID: 24742
			Half,
			// Token: 0x040060A7 RID: 24743
			Quarter,
			// Token: 0x040060A8 RID: 24744
			Eighth,
			// Token: 0x040060A9 RID: 24745
			Sixteenth
		}
	}
}

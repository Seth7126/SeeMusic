using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Text;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	// Token: 0x02000055 RID: 85
	public class RenderGraphLogger : Object
	{
		// Token: 0x060004FC RID: 1276 RVA: 0x00017258 File Offset: 0x00015458
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 926045, RefRangeEnd = 926046, XrefRangeStart = 926033, XrefRangeEnd = 926045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Initialize(string logName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(logName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphLogger.NativeMethodInfoPtr_Initialize_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x000172B4 File Offset: 0x000154B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 926046, XrefRangeEnd = 926049, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void IncrementIndentation(int value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphLogger.NativeMethodInfoPtr_IncrementIndentation_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x00017308 File Offset: 0x00015508
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 926049, XrefRangeEnd = 926053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DecrementIndentation(int value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphLogger.NativeMethodInfoPtr_DecrementIndentation_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x0001735C File Offset: 0x0001555C
		[CallerCount(17)]
		[CachedScanResults(RefRangeStart = 926057, RefRangeEnd = 926074, XrefRangeStart = 926053, XrefRangeEnd = 926057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LogLine(string format, Il2CppReferenceArray<Object> args = null)
		{
			if (args == null)
			{
				args = new Il2CppReferenceArray<Object>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphLogger.NativeMethodInfoPtr_LogLine_Public_Void_String_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x000173E4 File Offset: 0x000155E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 926074, XrefRangeEnd = 926079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetLog(string logName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(logName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphLogger.NativeMethodInfoPtr_GetLog_Public_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x00017448 File Offset: 0x00015648
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 926098, RefRangeEnd = 926100, XrefRangeStart = 926079, XrefRangeEnd = 926098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetAllLogs()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphLogger.NativeMethodInfoPtr_GetAllLogs_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x00017494 File Offset: 0x00015694
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 926109, RefRangeEnd = 926112, XrefRangeStart = 926100, XrefRangeEnd = 926109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderGraphLogger()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderGraphLogger>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphLogger.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x000174DF File Offset: 0x000156DF
		public void LogLine(string format, params Object[] args)
		{
			this.LogLine(format, new Il2CppReferenceArray<Object>(args));
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x000174F4 File Offset: 0x000156F4
		// Note: this type is marked as 'beforefieldinit'.
		static RenderGraphLogger()
		{
			Il2CppClassPointerStore<RenderGraphLogger>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering.RenderGraphModule", "RenderGraphLogger");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderGraphLogger>.NativeClassPtr);
			RenderGraphLogger.NativeFieldInfoPtr_m_LogMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphLogger>.NativeClassPtr, "m_LogMap");
			RenderGraphLogger.NativeFieldInfoPtr_m_CurrentBuilder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphLogger>.NativeClassPtr, "m_CurrentBuilder");
			RenderGraphLogger.NativeFieldInfoPtr_m_CurrentIndentation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphLogger>.NativeClassPtr, "m_CurrentIndentation");
			RenderGraphLogger.NativeMethodInfoPtr_Initialize_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphLogger>.NativeClassPtr, 100663719);
			RenderGraphLogger.NativeMethodInfoPtr_IncrementIndentation_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphLogger>.NativeClassPtr, 100663720);
			RenderGraphLogger.NativeMethodInfoPtr_DecrementIndentation_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphLogger>.NativeClassPtr, 100663721);
			RenderGraphLogger.NativeMethodInfoPtr_LogLine_Public_Void_String_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphLogger>.NativeClassPtr, 100663722);
			RenderGraphLogger.NativeMethodInfoPtr_GetLog_Public_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphLogger>.NativeClassPtr, 100663723);
			RenderGraphLogger.NativeMethodInfoPtr_GetAllLogs_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphLogger>.NativeClassPtr, 100663724);
			RenderGraphLogger.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphLogger>.NativeClassPtr, 100663725);
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public RenderGraphLogger(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000506 RID: 1286 RVA: 0x000175EC File Offset: 0x000157EC
		// (set) Token: 0x06000507 RID: 1287 RVA: 0x00017620 File Offset: 0x00015820
		public unsafe Dictionary<string, StringBuilder> m_LogMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphLogger.NativeFieldInfoPtr_m_LogMap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, StringBuilder>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphLogger.NativeFieldInfoPtr_m_LogMap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000508 RID: 1288 RVA: 0x00017648 File Offset: 0x00015848
		// (set) Token: 0x06000509 RID: 1289 RVA: 0x0001767C File Offset: 0x0001587C
		public unsafe StringBuilder m_CurrentBuilder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphLogger.NativeFieldInfoPtr_m_CurrentBuilder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphLogger.NativeFieldInfoPtr_m_CurrentBuilder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x0600050A RID: 1290 RVA: 0x000176A4 File Offset: 0x000158A4
		// (set) Token: 0x0600050B RID: 1291 RVA: 0x000176CC File Offset: 0x000158CC
		public unsafe int m_CurrentIndentation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphLogger.NativeFieldInfoPtr_m_CurrentIndentation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphLogger.NativeFieldInfoPtr_m_CurrentIndentation)) = value;
			}
		}

		// Token: 0x04000378 RID: 888
		private static readonly IntPtr NativeFieldInfoPtr_m_LogMap;

		// Token: 0x04000379 RID: 889
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentBuilder;

		// Token: 0x0400037A RID: 890
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentIndentation;

		// Token: 0x0400037B RID: 891
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Void_String_0;

		// Token: 0x0400037C RID: 892
		private static readonly IntPtr NativeMethodInfoPtr_IncrementIndentation_Public_Void_Int32_0;

		// Token: 0x0400037D RID: 893
		private static readonly IntPtr NativeMethodInfoPtr_DecrementIndentation_Public_Void_Int32_0;

		// Token: 0x0400037E RID: 894
		private static readonly IntPtr NativeMethodInfoPtr_LogLine_Public_Void_String_Il2CppReferenceArray_1_Object_0;

		// Token: 0x0400037F RID: 895
		private static readonly IntPtr NativeMethodInfoPtr_GetLog_Public_String_String_0;

		// Token: 0x04000380 RID: 896
		private static readonly IntPtr NativeMethodInfoPtr_GetAllLogs_Public_String_0;

		// Token: 0x04000381 RID: 897
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}

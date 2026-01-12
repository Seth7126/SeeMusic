using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000BA RID: 186
	public static class ExecuteEvents : Object
	{
		// Token: 0x06000C03 RID: 3075 RVA: 0x0003D6B8 File Offset: 0x0003B8B8
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 1005845, RefRangeEnd = 1005858, XrefRangeStart = 1005838, XrefRangeEnd = 1005845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T ValidateEventData<T>(BaseEventData data) where T : class
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.MethodInfoStoreGeneric_ValidateEventData_Public_Static_T_BaseEventData_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x06000C04 RID: 3076 RVA: 0x0003D710 File Offset: 0x0003B910
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1005858, XrefRangeEnd = 1005868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Execute(IPointerMoveHandler handler, BaseEventData eventData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.NativeMethodInfoPtr_Execute_Private_Static_Void_IPointerMoveHandler_BaseEventData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C05 RID: 3077 RVA: 0x0003D774 File Offset: 0x0003B974
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1005868, XrefRangeEnd = 1005878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Execute(IPointerEnterHandler handler, BaseEventData eventData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.NativeMethodInfoPtr_Execute_Private_Static_Void_IPointerEnterHandler_BaseEventData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C06 RID: 3078 RVA: 0x0003D7D8 File Offset: 0x0003B9D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1005878, XrefRangeEnd = 1005888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Execute(IPointerExitHandler handler, BaseEventData eventData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.NativeMethodInfoPtr_Execute_Private_Static_Void_IPointerExitHandler_BaseEventData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C07 RID: 3079 RVA: 0x0003D83C File Offset: 0x0003BA3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1005888, XrefRangeEnd = 1005898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Execute(IPointerDownHandler handler, BaseEventData eventData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.NativeMethodInfoPtr_Execute_Private_Static_Void_IPointerDownHandler_BaseEventData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C08 RID: 3080 RVA: 0x0003D8A0 File Offset: 0x0003BAA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1005898, XrefRangeEnd = 1005908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Execute(IPointerUpHandler handler, BaseEventData eventData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.NativeMethodInfoPtr_Execute_Private_Static_Void_IPointerUpHandler_BaseEventData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x0003D904 File Offset: 0x0003BB04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1005908, XrefRangeEnd = 1005918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Execute(IPointerClickHandler handler, BaseEventData eventData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.NativeMethodInfoPtr_Execute_Private_Static_Void_IPointerClickHandler_BaseEventData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C0A RID: 3082 RVA: 0x0003D968 File Offset: 0x0003BB68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1005918, XrefRangeEnd = 1005928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Execute(IInitializePotentialDragHandler handler, BaseEventData eventData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.NativeMethodInfoPtr_Execute_Private_Static_Void_IInitializePotentialDragHandler_BaseEventData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C0B RID: 3083 RVA: 0x0003D9CC File Offset: 0x0003BBCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1005928, XrefRangeEnd = 1005938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Execute(IBeginDragHandler handler, BaseEventData eventData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.NativeMethodInfoPtr_Execute_Private_Static_Void_IBeginDragHandler_BaseEventData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x0003DA30 File Offset: 0x0003BC30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1005938, XrefRangeEnd = 1005948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Execute(IDragHandler handler, BaseEventData eventData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.NativeMethodInfoPtr_Execute_Private_Static_Void_IDragHandler_BaseEventData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C0D RID: 3085 RVA: 0x0003DA94 File Offset: 0x0003BC94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1005948, XrefRangeEnd = 1005958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Execute(IEndDragHandler handler, BaseEventData eventData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.NativeMethodInfoPtr_Execute_Private_Static_Void_IEndDragHandler_BaseEventData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C0E RID: 3086 RVA: 0x0003DAF8 File Offset: 0x0003BCF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1005958, XrefRangeEnd = 1005968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Execute(IDropHandler handler, BaseEventData eventData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.NativeMethodInfoPtr_Execute_Private_Static_Void_IDropHandler_BaseEventData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C0F RID: 3087 RVA: 0x0003DB5C File Offset: 0x0003BD5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1005968, XrefRangeEnd = 1005978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Execute(IScrollHandler handler, BaseEventData eventData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.NativeMethodInfoPtr_Execute_Private_Static_Void_IScrollHandler_BaseEventData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C10 RID: 3088 RVA: 0x0003DBC0 File Offset: 0x0003BDC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1005978, XrefRangeEnd = 1005982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Execute(IUpdateSelectedHandler handler, BaseEventData eventData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.NativeMethodInfoPtr_Execute_Private_Static_Void_IUpdateSelectedHandler_BaseEventData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C11 RID: 3089 RVA: 0x0003DC24 File Offset: 0x0003BE24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1005982, XrefRangeEnd = 1005986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Execute(ISelectHandler handler, BaseEventData eventData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.NativeMethodInfoPtr_Execute_Private_Static_Void_ISelectHandler_BaseEventData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C12 RID: 3090 RVA: 0x0003DC88 File Offset: 0x0003BE88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1005986, XrefRangeEnd = 1005990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Execute(IDeselectHandler handler, BaseEventData eventData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.NativeMethodInfoPtr_Execute_Private_Static_Void_IDeselectHandler_BaseEventData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C13 RID: 3091 RVA: 0x0003DCEC File Offset: 0x0003BEEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1005990, XrefRangeEnd = 1006001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Execute(IMoveHandler handler, BaseEventData eventData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.NativeMethodInfoPtr_Execute_Private_Static_Void_IMoveHandler_BaseEventData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C14 RID: 3092 RVA: 0x0003DD50 File Offset: 0x0003BF50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1006001, XrefRangeEnd = 1006005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Execute(ISubmitHandler handler, BaseEventData eventData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.NativeMethodInfoPtr_Execute_Private_Static_Void_ISubmitHandler_BaseEventData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C15 RID: 3093 RVA: 0x0003DDB4 File Offset: 0x0003BFB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1006005, XrefRangeEnd = 1006009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Execute(ICancelHandler handler, BaseEventData eventData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.NativeMethodInfoPtr_Execute_Private_Static_Void_ICancelHandler_BaseEventData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x06000C16 RID: 3094 RVA: 0x0003DE18 File Offset: 0x0003C018
		public unsafe static ExecuteEvents.EventFunction<IPointerMoveHandler> pointerMoveHandler
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1006009, XrefRangeEnd = 1006013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.NativeMethodInfoPtr_get_pointerMoveHandler_Public_Static_get_EventFunction_1_IPointerMoveHandler_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExecuteEvents.EventFunction<IPointerMoveHandler>>(intPtr3) : null;
			}
		}

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x06000C17 RID: 3095 RVA: 0x0003DE60 File Offset: 0x0003C060
		public unsafe static ExecuteEvents.EventFunction<IPointerEnterHandler> pointerEnterHandler
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1006013, XrefRangeEnd = 1006017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.NativeMethodInfoPtr_get_pointerEnterHandler_Public_Static_get_EventFunction_1_IPointerEnterHandler_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExecuteEvents.EventFunction<IPointerEnterHandler>>(intPtr3) : null;
			}
		}

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06000C18 RID: 3096 RVA: 0x0003DEA8 File Offset: 0x0003C0A8
		public unsafe static ExecuteEvents.EventFunction<IPointerExitHandler> pointerExitHandler
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1006017, XrefRangeEnd = 1006021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.NativeMethodInfoPtr_get_pointerExitHandler_Public_Static_get_EventFunction_1_IPointerExitHandler_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExecuteEvents.EventFunction<IPointerExitHandler>>(intPtr3) : null;
			}
		}

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06000C19 RID: 3097 RVA: 0x0003DEF0 File Offset: 0x0003C0F0
		public unsafe static ExecuteEvents.EventFunction<IPointerDownHandler> pointerDownHandler
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1006021, XrefRangeEnd = 1006025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.NativeMethodInfoPtr_get_pointerDownHandler_Public_Static_get_EventFunction_1_IPointerDownHandler_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExecuteEvents.EventFunction<IPointerDownHandler>>(intPtr3) : null;
			}
		}

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06000C1A RID: 3098 RVA: 0x0003DF38 File Offset: 0x0003C138
		public unsafe static ExecuteEvents.EventFunction<IPointerUpHandler> pointerUpHandler
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1006025, XrefRangeEnd = 1006029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.NativeMethodInfoPtr_get_pointerUpHandler_Public_Static_get_EventFunction_1_IPointerUpHandler_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExecuteEvents.EventFunction<IPointerUpHandler>>(intPtr3) : null;
			}
		}

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x06000C1B RID: 3099 RVA: 0x0003DF80 File Offset: 0x0003C180
		public unsafe static ExecuteEvents.EventFunction<IPointerClickHandler> pointerClickHandler
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1006029, XrefRangeEnd = 1006033, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.NativeMethodInfoPtr_get_pointerClickHandler_Public_Static_get_EventFunction_1_IPointerClickHandler_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExecuteEvents.EventFunction<IPointerClickHandler>>(intPtr3) : null;
			}
		}

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x06000C1C RID: 3100 RVA: 0x0003DFC8 File Offset: 0x0003C1C8
		public unsafe static ExecuteEvents.EventFunction<IInitializePotentialDragHandler> initializePotentialDrag
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1006033, XrefRangeEnd = 1006037, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.NativeMethodInfoPtr_get_initializePotentialDrag_Public_Static_get_EventFunction_1_IInitializePotentialDragHandler_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExecuteEvents.EventFunction<IInitializePotentialDragHandler>>(intPtr3) : null;
			}
		}

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x06000C1D RID: 3101 RVA: 0x0003E010 File Offset: 0x0003C210
		public unsafe static ExecuteEvents.EventFunction<IBeginDragHandler> beginDragHandler
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1006037, XrefRangeEnd = 1006041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.NativeMethodInfoPtr_get_beginDragHandler_Public_Static_get_EventFunction_1_IBeginDragHandler_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExecuteEvents.EventFunction<IBeginDragHandler>>(intPtr3) : null;
			}
		}

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x06000C1E RID: 3102 RVA: 0x0003E058 File Offset: 0x0003C258
		public unsafe static ExecuteEvents.EventFunction<IDragHandler> dragHandler
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1006041, XrefRangeEnd = 1006045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.NativeMethodInfoPtr_get_dragHandler_Public_Static_get_EventFunction_1_IDragHandler_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExecuteEvents.EventFunction<IDragHandler>>(intPtr3) : null;
			}
		}

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x06000C1F RID: 3103 RVA: 0x0003E0A0 File Offset: 0x0003C2A0
		public unsafe static ExecuteEvents.EventFunction<IEndDragHandler> endDragHandler
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1006045, XrefRangeEnd = 1006049, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.NativeMethodInfoPtr_get_endDragHandler_Public_Static_get_EventFunction_1_IEndDragHandler_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExecuteEvents.EventFunction<IEndDragHandler>>(intPtr3) : null;
			}
		}

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x06000C20 RID: 3104 RVA: 0x0003E0E8 File Offset: 0x0003C2E8
		public unsafe static ExecuteEvents.EventFunction<IDropHandler> dropHandler
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1006049, XrefRangeEnd = 1006053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.NativeMethodInfoPtr_get_dropHandler_Public_Static_get_EventFunction_1_IDropHandler_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExecuteEvents.EventFunction<IDropHandler>>(intPtr3) : null;
			}
		}

		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x06000C21 RID: 3105 RVA: 0x0003E130 File Offset: 0x0003C330
		public unsafe static ExecuteEvents.EventFunction<IScrollHandler> scrollHandler
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1006053, XrefRangeEnd = 1006057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.NativeMethodInfoPtr_get_scrollHandler_Public_Static_get_EventFunction_1_IScrollHandler_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExecuteEvents.EventFunction<IScrollHandler>>(intPtr3) : null;
			}
		}

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x06000C22 RID: 3106 RVA: 0x0003E178 File Offset: 0x0003C378
		public unsafe static ExecuteEvents.EventFunction<IUpdateSelectedHandler> updateSelectedHandler
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1006057, XrefRangeEnd = 1006061, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.NativeMethodInfoPtr_get_updateSelectedHandler_Public_Static_get_EventFunction_1_IUpdateSelectedHandler_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExecuteEvents.EventFunction<IUpdateSelectedHandler>>(intPtr3) : null;
			}
		}

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x06000C23 RID: 3107 RVA: 0x0003E1C0 File Offset: 0x0003C3C0
		public unsafe static ExecuteEvents.EventFunction<ISelectHandler> selectHandler
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1006061, XrefRangeEnd = 1006065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.NativeMethodInfoPtr_get_selectHandler_Public_Static_get_EventFunction_1_ISelectHandler_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExecuteEvents.EventFunction<ISelectHandler>>(intPtr3) : null;
			}
		}

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x06000C24 RID: 3108 RVA: 0x0003E208 File Offset: 0x0003C408
		public unsafe static ExecuteEvents.EventFunction<IDeselectHandler> deselectHandler
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1006065, XrefRangeEnd = 1006069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.NativeMethodInfoPtr_get_deselectHandler_Public_Static_get_EventFunction_1_IDeselectHandler_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExecuteEvents.EventFunction<IDeselectHandler>>(intPtr3) : null;
			}
		}

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x06000C25 RID: 3109 RVA: 0x0003E250 File Offset: 0x0003C450
		public unsafe static ExecuteEvents.EventFunction<IMoveHandler> moveHandler
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1006069, XrefRangeEnd = 1006073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.NativeMethodInfoPtr_get_moveHandler_Public_Static_get_EventFunction_1_IMoveHandler_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExecuteEvents.EventFunction<IMoveHandler>>(intPtr3) : null;
			}
		}

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x06000C26 RID: 3110 RVA: 0x0003E298 File Offset: 0x0003C498
		public unsafe static ExecuteEvents.EventFunction<ISubmitHandler> submitHandler
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1006073, XrefRangeEnd = 1006077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.NativeMethodInfoPtr_get_submitHandler_Public_Static_get_EventFunction_1_ISubmitHandler_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExecuteEvents.EventFunction<ISubmitHandler>>(intPtr3) : null;
			}
		}

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x06000C27 RID: 3111 RVA: 0x0003E2E0 File Offset: 0x0003C4E0
		public unsafe static ExecuteEvents.EventFunction<ICancelHandler> cancelHandler
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1006077, XrefRangeEnd = 1006081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.NativeMethodInfoPtr_get_cancelHandler_Public_Static_get_EventFunction_1_ICancelHandler_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExecuteEvents.EventFunction<ICancelHandler>>(intPtr3) : null;
			}
		}

		// Token: 0x06000C28 RID: 3112 RVA: 0x0003E328 File Offset: 0x0003C528
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1006097, RefRangeEnd = 1006098, XrefRangeStart = 1006081, XrefRangeEnd = 1006097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetEventChain(GameObject root, IList<Transform> eventChain)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(root);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventChain);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.NativeMethodInfoPtr_GetEventChain_Private_Static_Void_GameObject_IList_1_Transform_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C29 RID: 3113 RVA: 0x0003E38C File Offset: 0x0003C58C
		[CallerCount(33)]
		[CachedScanResults(RefRangeStart = 1006139, RefRangeEnd = 1006172, XrefRangeStart = 1006098, XrefRangeEnd = 1006139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Execute<T>(GameObject target, BaseEventData eventData, ExecuteEvents.EventFunction<T> functor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventData);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(functor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.MethodInfoStoreGeneric_Execute_Public_Static_Boolean_GameObject_BaseEventData_EventFunction_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C2A RID: 3114 RVA: 0x0003E414 File Offset: 0x0003C614
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 1006188, RefRangeEnd = 1006203, XrefRangeStart = 1006172, XrefRangeEnd = 1006188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GameObject ExecuteHierarchy<T>(GameObject root, BaseEventData eventData, ExecuteEvents.EventFunction<T> callbackFunction)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(root);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventData);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callbackFunction);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.MethodInfoStoreGeneric_ExecuteHierarchy_Public_Static_GameObject_GameObject_BaseEventData_EventFunction_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x06000C2B RID: 3115 RVA: 0x0003E4A4 File Offset: 0x0003C6A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1006203, XrefRangeEnd = 1006213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ShouldSendToComponent<T>(Component component)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.MethodInfoStoreGeneric_ShouldSendToComponent_Private_Static_Boolean_Component_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C2C RID: 3116 RVA: 0x0003E4FC File Offset: 0x0003C6FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1006213, XrefRangeEnd = 1006251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetEventList<T>(GameObject go, IList<IEventSystemHandler> results)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(go);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(results);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.MethodInfoStoreGeneric_GetEventList_Private_Static_Void_GameObject_IList_1_IEventSystemHandler_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C2D RID: 3117 RVA: 0x0003E560 File Offset: 0x0003C760
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1006251, XrefRangeEnd = 1006264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CanHandleEvent<T>(GameObject go)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(go);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.MethodInfoStoreGeneric_CanHandleEvent_Public_Static_Boolean_GameObject_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C2E RID: 3118 RVA: 0x0003E5B8 File Offset: 0x0003C7B8
		[CallerCount(17)]
		[CachedScanResults(RefRangeStart = 1006279, RefRangeEnd = 1006296, XrefRangeStart = 1006264, XrefRangeEnd = 1006279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GameObject GetEventHandler<T>(GameObject root)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(root);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.MethodInfoStoreGeneric_GetEventHandler_Public_Static_GameObject_GameObject_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
			}
		}

		// Token: 0x06000C2F RID: 3119 RVA: 0x0003E618 File Offset: 0x0003C818
		// Note: this type is marked as 'beforefieldinit'.
		static ExecuteEvents()
		{
			Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.EventSystems", "ExecuteEvents");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr);
			ExecuteEvents.NativeFieldInfoPtr_s_PointerMoveHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, "s_PointerMoveHandler");
			ExecuteEvents.NativeFieldInfoPtr_s_PointerEnterHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, "s_PointerEnterHandler");
			ExecuteEvents.NativeFieldInfoPtr_s_PointerExitHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, "s_PointerExitHandler");
			ExecuteEvents.NativeFieldInfoPtr_s_PointerDownHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, "s_PointerDownHandler");
			ExecuteEvents.NativeFieldInfoPtr_s_PointerUpHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, "s_PointerUpHandler");
			ExecuteEvents.NativeFieldInfoPtr_s_PointerClickHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, "s_PointerClickHandler");
			ExecuteEvents.NativeFieldInfoPtr_s_InitializePotentialDragHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, "s_InitializePotentialDragHandler");
			ExecuteEvents.NativeFieldInfoPtr_s_BeginDragHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, "s_BeginDragHandler");
			ExecuteEvents.NativeFieldInfoPtr_s_DragHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, "s_DragHandler");
			ExecuteEvents.NativeFieldInfoPtr_s_EndDragHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, "s_EndDragHandler");
			ExecuteEvents.NativeFieldInfoPtr_s_DropHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, "s_DropHandler");
			ExecuteEvents.NativeFieldInfoPtr_s_ScrollHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, "s_ScrollHandler");
			ExecuteEvents.NativeFieldInfoPtr_s_UpdateSelectedHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, "s_UpdateSelectedHandler");
			ExecuteEvents.NativeFieldInfoPtr_s_SelectHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, "s_SelectHandler");
			ExecuteEvents.NativeFieldInfoPtr_s_DeselectHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, "s_DeselectHandler");
			ExecuteEvents.NativeFieldInfoPtr_s_MoveHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, "s_MoveHandler");
			ExecuteEvents.NativeFieldInfoPtr_s_SubmitHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, "s_SubmitHandler");
			ExecuteEvents.NativeFieldInfoPtr_s_CancelHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, "s_CancelHandler");
			ExecuteEvents.NativeFieldInfoPtr_s_InternalTransformList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, "s_InternalTransformList");
			ExecuteEvents.NativeMethodInfoPtr_ValidateEventData_Public_Static_T_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664956);
			ExecuteEvents.NativeMethodInfoPtr_Execute_Private_Static_Void_IPointerMoveHandler_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664957);
			ExecuteEvents.NativeMethodInfoPtr_Execute_Private_Static_Void_IPointerEnterHandler_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664958);
			ExecuteEvents.NativeMethodInfoPtr_Execute_Private_Static_Void_IPointerExitHandler_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664959);
			ExecuteEvents.NativeMethodInfoPtr_Execute_Private_Static_Void_IPointerDownHandler_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664960);
			ExecuteEvents.NativeMethodInfoPtr_Execute_Private_Static_Void_IPointerUpHandler_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664961);
			ExecuteEvents.NativeMethodInfoPtr_Execute_Private_Static_Void_IPointerClickHandler_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664962);
			ExecuteEvents.NativeMethodInfoPtr_Execute_Private_Static_Void_IInitializePotentialDragHandler_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664963);
			ExecuteEvents.NativeMethodInfoPtr_Execute_Private_Static_Void_IBeginDragHandler_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664964);
			ExecuteEvents.NativeMethodInfoPtr_Execute_Private_Static_Void_IDragHandler_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664965);
			ExecuteEvents.NativeMethodInfoPtr_Execute_Private_Static_Void_IEndDragHandler_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664966);
			ExecuteEvents.NativeMethodInfoPtr_Execute_Private_Static_Void_IDropHandler_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664967);
			ExecuteEvents.NativeMethodInfoPtr_Execute_Private_Static_Void_IScrollHandler_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664968);
			ExecuteEvents.NativeMethodInfoPtr_Execute_Private_Static_Void_IUpdateSelectedHandler_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664969);
			ExecuteEvents.NativeMethodInfoPtr_Execute_Private_Static_Void_ISelectHandler_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664970);
			ExecuteEvents.NativeMethodInfoPtr_Execute_Private_Static_Void_IDeselectHandler_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664971);
			ExecuteEvents.NativeMethodInfoPtr_Execute_Private_Static_Void_IMoveHandler_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664972);
			ExecuteEvents.NativeMethodInfoPtr_Execute_Private_Static_Void_ISubmitHandler_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664973);
			ExecuteEvents.NativeMethodInfoPtr_Execute_Private_Static_Void_ICancelHandler_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664974);
			ExecuteEvents.NativeMethodInfoPtr_get_pointerMoveHandler_Public_Static_get_EventFunction_1_IPointerMoveHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664975);
			ExecuteEvents.NativeMethodInfoPtr_get_pointerEnterHandler_Public_Static_get_EventFunction_1_IPointerEnterHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664976);
			ExecuteEvents.NativeMethodInfoPtr_get_pointerExitHandler_Public_Static_get_EventFunction_1_IPointerExitHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664977);
			ExecuteEvents.NativeMethodInfoPtr_get_pointerDownHandler_Public_Static_get_EventFunction_1_IPointerDownHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664978);
			ExecuteEvents.NativeMethodInfoPtr_get_pointerUpHandler_Public_Static_get_EventFunction_1_IPointerUpHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664979);
			ExecuteEvents.NativeMethodInfoPtr_get_pointerClickHandler_Public_Static_get_EventFunction_1_IPointerClickHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664980);
			ExecuteEvents.NativeMethodInfoPtr_get_initializePotentialDrag_Public_Static_get_EventFunction_1_IInitializePotentialDragHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664981);
			ExecuteEvents.NativeMethodInfoPtr_get_beginDragHandler_Public_Static_get_EventFunction_1_IBeginDragHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664982);
			ExecuteEvents.NativeMethodInfoPtr_get_dragHandler_Public_Static_get_EventFunction_1_IDragHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664983);
			ExecuteEvents.NativeMethodInfoPtr_get_endDragHandler_Public_Static_get_EventFunction_1_IEndDragHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664984);
			ExecuteEvents.NativeMethodInfoPtr_get_dropHandler_Public_Static_get_EventFunction_1_IDropHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664985);
			ExecuteEvents.NativeMethodInfoPtr_get_scrollHandler_Public_Static_get_EventFunction_1_IScrollHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664986);
			ExecuteEvents.NativeMethodInfoPtr_get_updateSelectedHandler_Public_Static_get_EventFunction_1_IUpdateSelectedHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664987);
			ExecuteEvents.NativeMethodInfoPtr_get_selectHandler_Public_Static_get_EventFunction_1_ISelectHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664988);
			ExecuteEvents.NativeMethodInfoPtr_get_deselectHandler_Public_Static_get_EventFunction_1_IDeselectHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664989);
			ExecuteEvents.NativeMethodInfoPtr_get_moveHandler_Public_Static_get_EventFunction_1_IMoveHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664990);
			ExecuteEvents.NativeMethodInfoPtr_get_submitHandler_Public_Static_get_EventFunction_1_ISubmitHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664991);
			ExecuteEvents.NativeMethodInfoPtr_get_cancelHandler_Public_Static_get_EventFunction_1_ICancelHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664992);
			ExecuteEvents.NativeMethodInfoPtr_GetEventChain_Private_Static_Void_GameObject_IList_1_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664993);
			ExecuteEvents.NativeMethodInfoPtr_Execute_Public_Static_Boolean_GameObject_BaseEventData_EventFunction_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664994);
			ExecuteEvents.NativeMethodInfoPtr_ExecuteHierarchy_Public_Static_GameObject_GameObject_BaseEventData_EventFunction_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664995);
			ExecuteEvents.NativeMethodInfoPtr_ShouldSendToComponent_Private_Static_Boolean_Component_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664996);
			ExecuteEvents.NativeMethodInfoPtr_GetEventList_Private_Static_Void_GameObject_IList_1_IEventSystemHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664997);
			ExecuteEvents.NativeMethodInfoPtr_CanHandleEvent_Public_Static_Boolean_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664998);
			ExecuteEvents.NativeMethodInfoPtr_GetEventHandler_Public_Static_GameObject_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, 100664999);
		}

		// Token: 0x06000C30 RID: 3120 RVA: 0x000025B8 File Offset: 0x000007B8
		public ExecuteEvents(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06000C31 RID: 3121 RVA: 0x0003EB34 File Offset: 0x0003CD34
		// (set) Token: 0x06000C32 RID: 3122 RVA: 0x0003EB5F File Offset: 0x0003CD5F
		public unsafe static ExecuteEvents.EventFunction<IPointerMoveHandler> s_PointerMoveHandler
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExecuteEvents.NativeFieldInfoPtr_s_PointerMoveHandler, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExecuteEvents.EventFunction<IPointerMoveHandler>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExecuteEvents.NativeFieldInfoPtr_s_PointerMoveHandler, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06000C33 RID: 3123 RVA: 0x0003EB74 File Offset: 0x0003CD74
		// (set) Token: 0x06000C34 RID: 3124 RVA: 0x0003EB9F File Offset: 0x0003CD9F
		public unsafe static ExecuteEvents.EventFunction<IPointerEnterHandler> s_PointerEnterHandler
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExecuteEvents.NativeFieldInfoPtr_s_PointerEnterHandler, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExecuteEvents.EventFunction<IPointerEnterHandler>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExecuteEvents.NativeFieldInfoPtr_s_PointerEnterHandler, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06000C35 RID: 3125 RVA: 0x0003EBB4 File Offset: 0x0003CDB4
		// (set) Token: 0x06000C36 RID: 3126 RVA: 0x0003EBDF File Offset: 0x0003CDDF
		public unsafe static ExecuteEvents.EventFunction<IPointerExitHandler> s_PointerExitHandler
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExecuteEvents.NativeFieldInfoPtr_s_PointerExitHandler, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExecuteEvents.EventFunction<IPointerExitHandler>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExecuteEvents.NativeFieldInfoPtr_s_PointerExitHandler, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06000C37 RID: 3127 RVA: 0x0003EBF4 File Offset: 0x0003CDF4
		// (set) Token: 0x06000C38 RID: 3128 RVA: 0x0003EC1F File Offset: 0x0003CE1F
		public unsafe static ExecuteEvents.EventFunction<IPointerDownHandler> s_PointerDownHandler
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExecuteEvents.NativeFieldInfoPtr_s_PointerDownHandler, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExecuteEvents.EventFunction<IPointerDownHandler>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExecuteEvents.NativeFieldInfoPtr_s_PointerDownHandler, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06000C39 RID: 3129 RVA: 0x0003EC34 File Offset: 0x0003CE34
		// (set) Token: 0x06000C3A RID: 3130 RVA: 0x0003EC5F File Offset: 0x0003CE5F
		public unsafe static ExecuteEvents.EventFunction<IPointerUpHandler> s_PointerUpHandler
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExecuteEvents.NativeFieldInfoPtr_s_PointerUpHandler, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExecuteEvents.EventFunction<IPointerUpHandler>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExecuteEvents.NativeFieldInfoPtr_s_PointerUpHandler, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06000C3B RID: 3131 RVA: 0x0003EC74 File Offset: 0x0003CE74
		// (set) Token: 0x06000C3C RID: 3132 RVA: 0x0003EC9F File Offset: 0x0003CE9F
		public unsafe static ExecuteEvents.EventFunction<IPointerClickHandler> s_PointerClickHandler
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExecuteEvents.NativeFieldInfoPtr_s_PointerClickHandler, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExecuteEvents.EventFunction<IPointerClickHandler>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExecuteEvents.NativeFieldInfoPtr_s_PointerClickHandler, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x06000C3D RID: 3133 RVA: 0x0003ECB4 File Offset: 0x0003CEB4
		// (set) Token: 0x06000C3E RID: 3134 RVA: 0x0003ECDF File Offset: 0x0003CEDF
		public unsafe static ExecuteEvents.EventFunction<IInitializePotentialDragHandler> s_InitializePotentialDragHandler
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExecuteEvents.NativeFieldInfoPtr_s_InitializePotentialDragHandler, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExecuteEvents.EventFunction<IInitializePotentialDragHandler>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExecuteEvents.NativeFieldInfoPtr_s_InitializePotentialDragHandler, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x06000C3F RID: 3135 RVA: 0x0003ECF4 File Offset: 0x0003CEF4
		// (set) Token: 0x06000C40 RID: 3136 RVA: 0x0003ED1F File Offset: 0x0003CF1F
		public unsafe static ExecuteEvents.EventFunction<IBeginDragHandler> s_BeginDragHandler
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExecuteEvents.NativeFieldInfoPtr_s_BeginDragHandler, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExecuteEvents.EventFunction<IBeginDragHandler>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExecuteEvents.NativeFieldInfoPtr_s_BeginDragHandler, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06000C41 RID: 3137 RVA: 0x0003ED34 File Offset: 0x0003CF34
		// (set) Token: 0x06000C42 RID: 3138 RVA: 0x0003ED5F File Offset: 0x0003CF5F
		public unsafe static ExecuteEvents.EventFunction<IDragHandler> s_DragHandler
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExecuteEvents.NativeFieldInfoPtr_s_DragHandler, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExecuteEvents.EventFunction<IDragHandler>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExecuteEvents.NativeFieldInfoPtr_s_DragHandler, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06000C43 RID: 3139 RVA: 0x0003ED74 File Offset: 0x0003CF74
		// (set) Token: 0x06000C44 RID: 3140 RVA: 0x0003ED9F File Offset: 0x0003CF9F
		public unsafe static ExecuteEvents.EventFunction<IEndDragHandler> s_EndDragHandler
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExecuteEvents.NativeFieldInfoPtr_s_EndDragHandler, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExecuteEvents.EventFunction<IEndDragHandler>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExecuteEvents.NativeFieldInfoPtr_s_EndDragHandler, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06000C45 RID: 3141 RVA: 0x0003EDB4 File Offset: 0x0003CFB4
		// (set) Token: 0x06000C46 RID: 3142 RVA: 0x0003EDDF File Offset: 0x0003CFDF
		public unsafe static ExecuteEvents.EventFunction<IDropHandler> s_DropHandler
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExecuteEvents.NativeFieldInfoPtr_s_DropHandler, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExecuteEvents.EventFunction<IDropHandler>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExecuteEvents.NativeFieldInfoPtr_s_DropHandler, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06000C47 RID: 3143 RVA: 0x0003EDF4 File Offset: 0x0003CFF4
		// (set) Token: 0x06000C48 RID: 3144 RVA: 0x0003EE1F File Offset: 0x0003D01F
		public unsafe static ExecuteEvents.EventFunction<IScrollHandler> s_ScrollHandler
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExecuteEvents.NativeFieldInfoPtr_s_ScrollHandler, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExecuteEvents.EventFunction<IScrollHandler>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExecuteEvents.NativeFieldInfoPtr_s_ScrollHandler, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06000C49 RID: 3145 RVA: 0x0003EE34 File Offset: 0x0003D034
		// (set) Token: 0x06000C4A RID: 3146 RVA: 0x0003EE5F File Offset: 0x0003D05F
		public unsafe static ExecuteEvents.EventFunction<IUpdateSelectedHandler> s_UpdateSelectedHandler
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExecuteEvents.NativeFieldInfoPtr_s_UpdateSelectedHandler, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExecuteEvents.EventFunction<IUpdateSelectedHandler>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExecuteEvents.NativeFieldInfoPtr_s_UpdateSelectedHandler, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06000C4B RID: 3147 RVA: 0x0003EE74 File Offset: 0x0003D074
		// (set) Token: 0x06000C4C RID: 3148 RVA: 0x0003EE9F File Offset: 0x0003D09F
		public unsafe static ExecuteEvents.EventFunction<ISelectHandler> s_SelectHandler
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExecuteEvents.NativeFieldInfoPtr_s_SelectHandler, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExecuteEvents.EventFunction<ISelectHandler>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExecuteEvents.NativeFieldInfoPtr_s_SelectHandler, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x06000C4D RID: 3149 RVA: 0x0003EEB4 File Offset: 0x0003D0B4
		// (set) Token: 0x06000C4E RID: 3150 RVA: 0x0003EEDF File Offset: 0x0003D0DF
		public unsafe static ExecuteEvents.EventFunction<IDeselectHandler> s_DeselectHandler
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExecuteEvents.NativeFieldInfoPtr_s_DeselectHandler, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExecuteEvents.EventFunction<IDeselectHandler>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExecuteEvents.NativeFieldInfoPtr_s_DeselectHandler, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06000C4F RID: 3151 RVA: 0x0003EEF4 File Offset: 0x0003D0F4
		// (set) Token: 0x06000C50 RID: 3152 RVA: 0x0003EF1F File Offset: 0x0003D11F
		public unsafe static ExecuteEvents.EventFunction<IMoveHandler> s_MoveHandler
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExecuteEvents.NativeFieldInfoPtr_s_MoveHandler, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExecuteEvents.EventFunction<IMoveHandler>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExecuteEvents.NativeFieldInfoPtr_s_MoveHandler, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06000C51 RID: 3153 RVA: 0x0003EF34 File Offset: 0x0003D134
		// (set) Token: 0x06000C52 RID: 3154 RVA: 0x0003EF5F File Offset: 0x0003D15F
		public unsafe static ExecuteEvents.EventFunction<ISubmitHandler> s_SubmitHandler
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExecuteEvents.NativeFieldInfoPtr_s_SubmitHandler, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExecuteEvents.EventFunction<ISubmitHandler>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExecuteEvents.NativeFieldInfoPtr_s_SubmitHandler, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06000C53 RID: 3155 RVA: 0x0003EF74 File Offset: 0x0003D174
		// (set) Token: 0x06000C54 RID: 3156 RVA: 0x0003EF9F File Offset: 0x0003D19F
		public unsafe static ExecuteEvents.EventFunction<ICancelHandler> s_CancelHandler
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExecuteEvents.NativeFieldInfoPtr_s_CancelHandler, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExecuteEvents.EventFunction<ICancelHandler>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExecuteEvents.NativeFieldInfoPtr_s_CancelHandler, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06000C55 RID: 3157 RVA: 0x0003EFB4 File Offset: 0x0003D1B4
		// (set) Token: 0x06000C56 RID: 3158 RVA: 0x0003EFDF File Offset: 0x0003D1DF
		public unsafe static List<Transform> s_InternalTransformList
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExecuteEvents.NativeFieldInfoPtr_s_InternalTransformList, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Transform>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExecuteEvents.NativeFieldInfoPtr_s_InternalTransformList, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400096C RID: 2412
		private static readonly IntPtr NativeFieldInfoPtr_s_PointerMoveHandler;

		// Token: 0x0400096D RID: 2413
		private static readonly IntPtr NativeFieldInfoPtr_s_PointerEnterHandler;

		// Token: 0x0400096E RID: 2414
		private static readonly IntPtr NativeFieldInfoPtr_s_PointerExitHandler;

		// Token: 0x0400096F RID: 2415
		private static readonly IntPtr NativeFieldInfoPtr_s_PointerDownHandler;

		// Token: 0x04000970 RID: 2416
		private static readonly IntPtr NativeFieldInfoPtr_s_PointerUpHandler;

		// Token: 0x04000971 RID: 2417
		private static readonly IntPtr NativeFieldInfoPtr_s_PointerClickHandler;

		// Token: 0x04000972 RID: 2418
		private static readonly IntPtr NativeFieldInfoPtr_s_InitializePotentialDragHandler;

		// Token: 0x04000973 RID: 2419
		private static readonly IntPtr NativeFieldInfoPtr_s_BeginDragHandler;

		// Token: 0x04000974 RID: 2420
		private static readonly IntPtr NativeFieldInfoPtr_s_DragHandler;

		// Token: 0x04000975 RID: 2421
		private static readonly IntPtr NativeFieldInfoPtr_s_EndDragHandler;

		// Token: 0x04000976 RID: 2422
		private static readonly IntPtr NativeFieldInfoPtr_s_DropHandler;

		// Token: 0x04000977 RID: 2423
		private static readonly IntPtr NativeFieldInfoPtr_s_ScrollHandler;

		// Token: 0x04000978 RID: 2424
		private static readonly IntPtr NativeFieldInfoPtr_s_UpdateSelectedHandler;

		// Token: 0x04000979 RID: 2425
		private static readonly IntPtr NativeFieldInfoPtr_s_SelectHandler;

		// Token: 0x0400097A RID: 2426
		private static readonly IntPtr NativeFieldInfoPtr_s_DeselectHandler;

		// Token: 0x0400097B RID: 2427
		private static readonly IntPtr NativeFieldInfoPtr_s_MoveHandler;

		// Token: 0x0400097C RID: 2428
		private static readonly IntPtr NativeFieldInfoPtr_s_SubmitHandler;

		// Token: 0x0400097D RID: 2429
		private static readonly IntPtr NativeFieldInfoPtr_s_CancelHandler;

		// Token: 0x0400097E RID: 2430
		private static readonly IntPtr NativeFieldInfoPtr_s_InternalTransformList;

		// Token: 0x0400097F RID: 2431
		private static readonly IntPtr NativeMethodInfoPtr_ValidateEventData_Public_Static_T_BaseEventData_0;

		// Token: 0x04000980 RID: 2432
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Private_Static_Void_IPointerMoveHandler_BaseEventData_0;

		// Token: 0x04000981 RID: 2433
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Private_Static_Void_IPointerEnterHandler_BaseEventData_0;

		// Token: 0x04000982 RID: 2434
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Private_Static_Void_IPointerExitHandler_BaseEventData_0;

		// Token: 0x04000983 RID: 2435
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Private_Static_Void_IPointerDownHandler_BaseEventData_0;

		// Token: 0x04000984 RID: 2436
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Private_Static_Void_IPointerUpHandler_BaseEventData_0;

		// Token: 0x04000985 RID: 2437
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Private_Static_Void_IPointerClickHandler_BaseEventData_0;

		// Token: 0x04000986 RID: 2438
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Private_Static_Void_IInitializePotentialDragHandler_BaseEventData_0;

		// Token: 0x04000987 RID: 2439
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Private_Static_Void_IBeginDragHandler_BaseEventData_0;

		// Token: 0x04000988 RID: 2440
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Private_Static_Void_IDragHandler_BaseEventData_0;

		// Token: 0x04000989 RID: 2441
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Private_Static_Void_IEndDragHandler_BaseEventData_0;

		// Token: 0x0400098A RID: 2442
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Private_Static_Void_IDropHandler_BaseEventData_0;

		// Token: 0x0400098B RID: 2443
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Private_Static_Void_IScrollHandler_BaseEventData_0;

		// Token: 0x0400098C RID: 2444
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Private_Static_Void_IUpdateSelectedHandler_BaseEventData_0;

		// Token: 0x0400098D RID: 2445
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Private_Static_Void_ISelectHandler_BaseEventData_0;

		// Token: 0x0400098E RID: 2446
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Private_Static_Void_IDeselectHandler_BaseEventData_0;

		// Token: 0x0400098F RID: 2447
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Private_Static_Void_IMoveHandler_BaseEventData_0;

		// Token: 0x04000990 RID: 2448
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Private_Static_Void_ISubmitHandler_BaseEventData_0;

		// Token: 0x04000991 RID: 2449
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Private_Static_Void_ICancelHandler_BaseEventData_0;

		// Token: 0x04000992 RID: 2450
		private static readonly IntPtr NativeMethodInfoPtr_get_pointerMoveHandler_Public_Static_get_EventFunction_1_IPointerMoveHandler_0;

		// Token: 0x04000993 RID: 2451
		private static readonly IntPtr NativeMethodInfoPtr_get_pointerEnterHandler_Public_Static_get_EventFunction_1_IPointerEnterHandler_0;

		// Token: 0x04000994 RID: 2452
		private static readonly IntPtr NativeMethodInfoPtr_get_pointerExitHandler_Public_Static_get_EventFunction_1_IPointerExitHandler_0;

		// Token: 0x04000995 RID: 2453
		private static readonly IntPtr NativeMethodInfoPtr_get_pointerDownHandler_Public_Static_get_EventFunction_1_IPointerDownHandler_0;

		// Token: 0x04000996 RID: 2454
		private static readonly IntPtr NativeMethodInfoPtr_get_pointerUpHandler_Public_Static_get_EventFunction_1_IPointerUpHandler_0;

		// Token: 0x04000997 RID: 2455
		private static readonly IntPtr NativeMethodInfoPtr_get_pointerClickHandler_Public_Static_get_EventFunction_1_IPointerClickHandler_0;

		// Token: 0x04000998 RID: 2456
		private static readonly IntPtr NativeMethodInfoPtr_get_initializePotentialDrag_Public_Static_get_EventFunction_1_IInitializePotentialDragHandler_0;

		// Token: 0x04000999 RID: 2457
		private static readonly IntPtr NativeMethodInfoPtr_get_beginDragHandler_Public_Static_get_EventFunction_1_IBeginDragHandler_0;

		// Token: 0x0400099A RID: 2458
		private static readonly IntPtr NativeMethodInfoPtr_get_dragHandler_Public_Static_get_EventFunction_1_IDragHandler_0;

		// Token: 0x0400099B RID: 2459
		private static readonly IntPtr NativeMethodInfoPtr_get_endDragHandler_Public_Static_get_EventFunction_1_IEndDragHandler_0;

		// Token: 0x0400099C RID: 2460
		private static readonly IntPtr NativeMethodInfoPtr_get_dropHandler_Public_Static_get_EventFunction_1_IDropHandler_0;

		// Token: 0x0400099D RID: 2461
		private static readonly IntPtr NativeMethodInfoPtr_get_scrollHandler_Public_Static_get_EventFunction_1_IScrollHandler_0;

		// Token: 0x0400099E RID: 2462
		private static readonly IntPtr NativeMethodInfoPtr_get_updateSelectedHandler_Public_Static_get_EventFunction_1_IUpdateSelectedHandler_0;

		// Token: 0x0400099F RID: 2463
		private static readonly IntPtr NativeMethodInfoPtr_get_selectHandler_Public_Static_get_EventFunction_1_ISelectHandler_0;

		// Token: 0x040009A0 RID: 2464
		private static readonly IntPtr NativeMethodInfoPtr_get_deselectHandler_Public_Static_get_EventFunction_1_IDeselectHandler_0;

		// Token: 0x040009A1 RID: 2465
		private static readonly IntPtr NativeMethodInfoPtr_get_moveHandler_Public_Static_get_EventFunction_1_IMoveHandler_0;

		// Token: 0x040009A2 RID: 2466
		private static readonly IntPtr NativeMethodInfoPtr_get_submitHandler_Public_Static_get_EventFunction_1_ISubmitHandler_0;

		// Token: 0x040009A3 RID: 2467
		private static readonly IntPtr NativeMethodInfoPtr_get_cancelHandler_Public_Static_get_EventFunction_1_ICancelHandler_0;

		// Token: 0x040009A4 RID: 2468
		private static readonly IntPtr NativeMethodInfoPtr_GetEventChain_Private_Static_Void_GameObject_IList_1_Transform_0;

		// Token: 0x040009A5 RID: 2469
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Static_Boolean_GameObject_BaseEventData_EventFunction_1_T_0;

		// Token: 0x040009A6 RID: 2470
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteHierarchy_Public_Static_GameObject_GameObject_BaseEventData_EventFunction_1_T_0;

		// Token: 0x040009A7 RID: 2471
		private static readonly IntPtr NativeMethodInfoPtr_ShouldSendToComponent_Private_Static_Boolean_Component_0;

		// Token: 0x040009A8 RID: 2472
		private static readonly IntPtr NativeMethodInfoPtr_GetEventList_Private_Static_Void_GameObject_IList_1_IEventSystemHandler_0;

		// Token: 0x040009A9 RID: 2473
		private static readonly IntPtr NativeMethodInfoPtr_CanHandleEvent_Public_Static_Boolean_GameObject_0;

		// Token: 0x040009AA RID: 2474
		private static readonly IntPtr NativeMethodInfoPtr_GetEventHandler_Public_Static_GameObject_GameObject_0;

		// Token: 0x020000BB RID: 187
		public sealed class EventFunction<T1> : MulticastDelegate
		{
			// Token: 0x06000C57 RID: 3159 RVA: 0x0003EFF4 File Offset: 0x0003D1F4
			[CallerCount(77)]
			[CachedScanResults(RefRangeStart = 20747, RefRangeEnd = 20824, XrefRangeStart = 20747, XrefRangeEnd = 20824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EventFunction(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExecuteEvents.EventFunction<T1>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.EventFunction<T1>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000C58 RID: 3160 RVA: 0x0003F06C File Offset: 0x0003D26C
			[CallerCount(0)]
			public unsafe void Invoke(T1 handler, BaseEventData eventData)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T1).IsValueType)
					{
						T1 t = handler;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref handler;
					}
					ptr2 = intPtr;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventData);
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.EventFunction<T1>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_T1_BaseEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}

			// Token: 0x06000C59 RID: 3161 RVA: 0x0003F11C File Offset: 0x0003D31C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(T1 handler, BaseEventData eventData, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T1).IsValueType)
					{
						T1 t = handler;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref handler;
					}
					ptr2 = intPtr;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventData);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.EventFunction<T1>.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_T1_BaseEventData_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr2;
				return (intPtr4 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr4) : null;
			}

			// Token: 0x06000C5A RID: 3162 RVA: 0x0003F210 File Offset: 0x0003D410
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecuteEvents.EventFunction<T1>.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000C5B RID: 3163 RVA: 0x0003F26C File Offset: 0x0003D46C
			// Note: this type is marked as 'beforefieldinit'.
			static EventFunction()
			{
				Il2CppClassPointerStore<ExecuteEvents.EventFunction<T1>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr, "EventFunction`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T1>.NativeClassPtr)) })).TypeHandle.value);
				ExecuteEvents.EventFunction<T1>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents.EventFunction<T1>>.NativeClassPtr, 100665001);
				ExecuteEvents.EventFunction<T1>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_T1_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents.EventFunction<T1>>.NativeClassPtr, 100665002);
				ExecuteEvents.EventFunction<T1>.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_T1_BaseEventData_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents.EventFunction<T1>>.NativeClassPtr, 100665003);
				ExecuteEvents.EventFunction<T1>.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecuteEvents.EventFunction<T1>>.NativeClassPtr, 100665004);
			}

			// Token: 0x06000C5C RID: 3164 RVA: 0x00015BC9 File Offset: 0x00013DC9
			public EventFunction(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000C5D RID: 3165 RVA: 0x0003F318 File Offset: 0x0003D518
			public static implicit operator ExecuteEvents.EventFunction<T1>(Action<T1, BaseEventData> A_0)
			{
				return DelegateSupport.ConvertDelegate<ExecuteEvents.EventFunction<T1>>(A_0);
			}

			// Token: 0x06000C5E RID: 3166 RVA: 0x0003F320 File Offset: 0x0003D520
			public static ExecuteEvents.EventFunction<T1>operator +(ExecuteEvents.EventFunction<T1> A_0, ExecuteEvents.EventFunction<T1> A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<ExecuteEvents.EventFunction<T1>>();
			}

			// Token: 0x06000C5F RID: 3167 RVA: 0x0003F32E File Offset: 0x0003D52E
			public static ExecuteEvents.EventFunction<T1>operator -(ExecuteEvents.EventFunction<T1> A_0, ExecuteEvents.EventFunction<T1> A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<ExecuteEvents.EventFunction<T1>>();
				}
				return delegate2;
			}

			// Token: 0x040009AB RID: 2475
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040009AC RID: 2476
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_T1_BaseEventData_0;

			// Token: 0x040009AD RID: 2477
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_T1_BaseEventData_AsyncCallback_Object_0;

			// Token: 0x040009AE RID: 2478
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x020000BC RID: 188
		private sealed class MethodInfoStoreGeneric_ValidateEventData_Public_Static_T_BaseEventData_0<T>
		{
			// Token: 0x040009AF RID: 2479
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ExecuteEvents.NativeMethodInfoPtr_ValidateEventData_Public_Static_T_BaseEventData_0, Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000BD RID: 189
		private sealed class MethodInfoStoreGeneric_Execute_Public_Static_Boolean_GameObject_BaseEventData_EventFunction_1_T_0<T>
		{
			// Token: 0x040009B0 RID: 2480
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ExecuteEvents.NativeMethodInfoPtr_Execute_Public_Static_Boolean_GameObject_BaseEventData_EventFunction_1_T_0, Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000BE RID: 190
		private sealed class MethodInfoStoreGeneric_ExecuteHierarchy_Public_Static_GameObject_GameObject_BaseEventData_EventFunction_1_T_0<T>
		{
			// Token: 0x040009B1 RID: 2481
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ExecuteEvents.NativeMethodInfoPtr_ExecuteHierarchy_Public_Static_GameObject_GameObject_BaseEventData_EventFunction_1_T_0, Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000BF RID: 191
		private sealed class MethodInfoStoreGeneric_ShouldSendToComponent_Private_Static_Boolean_Component_0<T>
		{
			// Token: 0x040009B2 RID: 2482
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ExecuteEvents.NativeMethodInfoPtr_ShouldSendToComponent_Private_Static_Boolean_Component_0, Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000C0 RID: 192
		private sealed class MethodInfoStoreGeneric_GetEventList_Private_Static_Void_GameObject_IList_1_IEventSystemHandler_0<T>
		{
			// Token: 0x040009B3 RID: 2483
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ExecuteEvents.NativeMethodInfoPtr_GetEventList_Private_Static_Void_GameObject_IList_1_IEventSystemHandler_0, Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000C1 RID: 193
		private sealed class MethodInfoStoreGeneric_CanHandleEvent_Public_Static_Boolean_GameObject_0<T>
		{
			// Token: 0x040009B4 RID: 2484
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ExecuteEvents.NativeMethodInfoPtr_CanHandleEvent_Public_Static_Boolean_GameObject_0, Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000C2 RID: 194
		private sealed class MethodInfoStoreGeneric_GetEventHandler_Public_Static_GameObject_GameObject_0<T>
		{
			// Token: 0x040009B5 RID: 2485
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ExecuteEvents.NativeMethodInfoPtr_GetEventHandler_Public_Static_GameObject_GameObject_0, Il2CppClassPointerStore<ExecuteEvents>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}

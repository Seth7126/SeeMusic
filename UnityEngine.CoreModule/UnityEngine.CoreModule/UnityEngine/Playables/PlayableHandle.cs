using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace UnityEngine.Playables
{
	// Token: 0x0200095F RID: 2399
	[StructLayout(2)]
	public struct PlayableHandle
	{
		// Token: 0x060032EE RID: 13038 RVA: 0x000A5118 File Offset: 0x000A3318
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845659, RefRangeEnd = 845660, XrefRangeStart = 845649, XrefRangeEnd = 845659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T GetObject<T>() where T : class
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.MethodInfoStoreGeneric_GetObject_Internal_T_0<T>.Pointer, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x060032EF RID: 13039 RVA: 0x000A5158 File Offset: 0x000A3358
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 845668, RefRangeEnd = 845670, XrefRangeStart = 845660, XrefRangeEnd = 845668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsPlayableOfType<T>()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.MethodInfoStoreGeneric_IsPlayableOfType_Internal_Boolean_0<T>.Pointer, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x060032F0 RID: 13040 RVA: 0x000A519C File Offset: 0x000A339C
		public unsafe static PlayableHandle Null
		{
			[CallerCount(29)]
			[CachedScanResults(RefRangeStart = 845674, RefRangeEnd = 845703, XrefRangeStart = 845670, XrefRangeEnd = 845674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_get_Null_Public_Static_get_PlayableHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060032F1 RID: 13041 RVA: 0x000A51E0 File Offset: 0x000A33E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845711, RefRangeEnd = 845712, XrefRangeStart = 845703, XrefRangeEnd = 845711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Playable GetInput(int inputPort)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref inputPort;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_GetInput_Internal_Playable_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060032F2 RID: 13042 RVA: 0x000A5234 File Offset: 0x000A3434
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845719, RefRangeEnd = 845720, XrefRangeStart = 845712, XrefRangeEnd = 845719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SetInputWeight(int inputIndex, float weight)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref inputIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weight;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_SetInputWeight_Internal_Boolean_Int32_Single_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060032F3 RID: 13043 RVA: 0x000A529C File Offset: 0x000A349C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845727, RefRangeEnd = 845728, XrefRangeStart = 845720, XrefRangeEnd = 845727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetInputWeight(int inputIndex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref inputIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_GetInputWeight_Internal_Single_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060032F4 RID: 13044 RVA: 0x000A52F0 File Offset: 0x000A34F0
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 845732, RefRangeEnd = 845742, XrefRangeStart = 845728, XrefRangeEnd = 845732, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(PlayableHandle x, PlayableHandle y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_PlayableHandle_PlayableHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060032F5 RID: 13045 RVA: 0x000A5358 File Offset: 0x000A3558
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845742, XrefRangeEnd = 845751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object p)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060032F6 RID: 13046 RVA: 0x000A53B0 File Offset: 0x000A35B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845751, XrefRangeEnd = 845755, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(PlayableHandle other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_PlayableHandle_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060032F7 RID: 13047 RVA: 0x000A5404 File Offset: 0x000A3604
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845755, XrefRangeEnd = 845757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060032F8 RID: 13048 RVA: 0x000A5448 File Offset: 0x000A3648
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845757, XrefRangeEnd = 845758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CompareVersion(PlayableHandle lhs, PlayableHandle rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_CompareVersion_Internal_Static_Boolean_PlayableHandle_PlayableHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060032F9 RID: 13049 RVA: 0x000A54B0 File Offset: 0x000A36B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845758, XrefRangeEnd = 845762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CheckInputBounds(int inputIndex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref inputIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_CheckInputBounds_Internal_Boolean_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060032FA RID: 13050 RVA: 0x000A5504 File Offset: 0x000A3704
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 845766, RefRangeEnd = 845769, XrefRangeStart = 845762, XrefRangeEnd = 845766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CheckInputBounds(int inputIndex, bool acceptAny)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref inputIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref acceptAny;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_CheckInputBounds_Internal_Boolean_Int32_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060032FB RID: 13051 RVA: 0x000A556C File Offset: 0x000A376C
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 845774, RefRangeEnd = 845794, XrefRangeStart = 845769, XrefRangeEnd = 845774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsValid()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_IsValid_Internal_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060032FC RID: 13052 RVA: 0x000A55B0 File Offset: 0x000A37B0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 845799, RefRangeEnd = 845801, XrefRangeStart = 845794, XrefRangeEnd = 845799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Type GetPlayableType()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_GetPlayableType_Internal_Type_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x060032FD RID: 13053 RVA: 0x000A55F8 File Offset: 0x000A37F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845806, RefRangeEnd = 845807, XrefRangeStart = 845801, XrefRangeEnd = 845806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetScriptInstance(Object scriptInstance)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(scriptInstance);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_SetScriptInstance_Internal_Void_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060032FE RID: 13054 RVA: 0x000A5644 File Offset: 0x000A3844
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845812, RefRangeEnd = 845813, XrefRangeStart = 845807, XrefRangeEnd = 845812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayState GetPlayState()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_GetPlayState_Internal_PlayState_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060032FF RID: 13055 RVA: 0x000A5688 File Offset: 0x000A3888
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845818, RefRangeEnd = 845819, XrefRangeStart = 845813, XrefRangeEnd = 845818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Play()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_Play_Internal_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003300 RID: 13056 RVA: 0x000A56BC File Offset: 0x000A38BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845824, RefRangeEnd = 845825, XrefRangeStart = 845819, XrefRangeEnd = 845824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pause()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_Pause_Internal_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003301 RID: 13057 RVA: 0x000A56F0 File Offset: 0x000A38F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845830, RefRangeEnd = 845831, XrefRangeStart = 845825, XrefRangeEnd = 845830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetSpeed(double value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_SetSpeed_Internal_Void_Double_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003302 RID: 13058 RVA: 0x000A5738 File Offset: 0x000A3938
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845836, RefRangeEnd = 845837, XrefRangeStart = 845831, XrefRangeEnd = 845836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe double GetTime()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_GetTime_Internal_Double_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003303 RID: 13059 RVA: 0x000A577C File Offset: 0x000A397C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845842, RefRangeEnd = 845843, XrefRangeStart = 845837, XrefRangeEnd = 845842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTime(double value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_SetTime_Internal_Void_Double_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003304 RID: 13060 RVA: 0x000A57C4 File Offset: 0x000A39C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845848, RefRangeEnd = 845849, XrefRangeStart = 845843, XrefRangeEnd = 845848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsDone()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_IsDone_Internal_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003305 RID: 13061 RVA: 0x000A5808 File Offset: 0x000A3A08
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845854, RefRangeEnd = 845855, XrefRangeStart = 845849, XrefRangeEnd = 845854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe double GetDuration()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_GetDuration_Internal_Double_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003306 RID: 13062 RVA: 0x000A584C File Offset: 0x000A3A4C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845860, RefRangeEnd = 845861, XrefRangeStart = 845855, XrefRangeEnd = 845860, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetDuration(double value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_SetDuration_Internal_Void_Double_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003307 RID: 13063 RVA: 0x000A5894 File Offset: 0x000A3A94
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845866, RefRangeEnd = 845867, XrefRangeStart = 845861, XrefRangeEnd = 845866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetPropagateSetTime(bool value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_SetPropagateSetTime_Internal_Void_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003308 RID: 13064 RVA: 0x000A58DC File Offset: 0x000A3ADC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 845872, RefRangeEnd = 845876, XrefRangeStart = 845867, XrefRangeEnd = 845872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetInputCount()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_GetInputCount_Internal_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003309 RID: 13065 RVA: 0x000A5920 File Offset: 0x000A3B20
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 845881, RefRangeEnd = 845894, XrefRangeStart = 845876, XrefRangeEnd = 845881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetInputCount(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_SetInputCount_Internal_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600330A RID: 13066 RVA: 0x000A5968 File Offset: 0x000A3B68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845899, RefRangeEnd = 845900, XrefRangeStart = 845894, XrefRangeEnd = 845899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetInputWeight(PlayableHandle input, float weight)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref input;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weight;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_SetInputWeight_Internal_Void_PlayableHandle_Single_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600330B RID: 13067 RVA: 0x000A59C0 File Offset: 0x000A3BC0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845907, RefRangeEnd = 845908, XrefRangeStart = 845900, XrefRangeEnd = 845907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTraversalMode(PlayableTraversalMode mode)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_SetTraversalMode_Internal_Void_PlayableTraversalMode_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600330C RID: 13068 RVA: 0x000A5A08 File Offset: 0x000A3C08
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845913, RefRangeEnd = 845914, XrefRangeStart = 845908, XrefRangeEnd = 845913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DirectorWrapMode GetTimeWrapMode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_GetTimeWrapMode_Internal_DirectorWrapMode_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600330D RID: 13069 RVA: 0x000A5A4C File Offset: 0x000A3C4C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845919, RefRangeEnd = 845920, XrefRangeStart = 845914, XrefRangeEnd = 845919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTimeWrapMode(DirectorWrapMode mode)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_SetTimeWrapMode_Internal_Void_DirectorWrapMode_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600330E RID: 13070 RVA: 0x000A5A94 File Offset: 0x000A3C94
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845925, RefRangeEnd = 845926, XrefRangeStart = 845920, XrefRangeEnd = 845925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetScriptInstance()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_GetScriptInstance_Private_Object_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x0600330F RID: 13071 RVA: 0x000A5ADC File Offset: 0x000A3CDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845926, XrefRangeEnd = 845931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayableHandle GetInputHandle(int index)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_GetInputHandle_Private_PlayableHandle_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003310 RID: 13072 RVA: 0x000A5B30 File Offset: 0x000A3D30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845931, XrefRangeEnd = 845936, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetInputWeightFromIndex(int index, float weight)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weight;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_SetInputWeightFromIndex_Private_Void_Int32_Single_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003311 RID: 13073 RVA: 0x000A5B88 File Offset: 0x000A3D88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845936, XrefRangeEnd = 845941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetInputWeightFromIndex(int index)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_GetInputWeightFromIndex_Private_Single_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003312 RID: 13074 RVA: 0x000A5BDC File Offset: 0x000A3DDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845941, XrefRangeEnd = 845943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsValid_Injected(ref PlayableHandle _unity_self)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_IsValid_Injected_Private_Static_Boolean_byref_PlayableHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003313 RID: 13075 RVA: 0x000A5C30 File Offset: 0x000A3E30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845943, XrefRangeEnd = 845945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetPlayableType_Injected(ref PlayableHandle _unity_self)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_GetPlayableType_Injected_Private_Static_Type_byref_PlayableHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06003314 RID: 13076 RVA: 0x000A5C8C File Offset: 0x000A3E8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845945, XrefRangeEnd = 845947, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetScriptInstance_Injected(ref PlayableHandle _unity_self, Object scriptInstance)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(scriptInstance);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_SetScriptInstance_Injected_Private_Static_Void_byref_PlayableHandle_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003315 RID: 13077 RVA: 0x000A5CEC File Offset: 0x000A3EEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845947, XrefRangeEnd = 845949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PlayState GetPlayState_Injected(ref PlayableHandle _unity_self)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_GetPlayState_Injected_Private_Static_PlayState_byref_PlayableHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003316 RID: 13078 RVA: 0x000A5D40 File Offset: 0x000A3F40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845949, XrefRangeEnd = 845951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Play_Injected(ref PlayableHandle _unity_self)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_Play_Injected_Private_Static_Void_byref_PlayableHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003317 RID: 13079 RVA: 0x000A5D88 File Offset: 0x000A3F88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845951, XrefRangeEnd = 845953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Pause_Injected(ref PlayableHandle _unity_self)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_Pause_Injected_Private_Static_Void_byref_PlayableHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003318 RID: 13080 RVA: 0x000A5DD0 File Offset: 0x000A3FD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845953, XrefRangeEnd = 845955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetSpeed_Injected(ref PlayableHandle _unity_self, double value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_SetSpeed_Injected_Private_Static_Void_byref_PlayableHandle_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003319 RID: 13081 RVA: 0x000A5E2C File Offset: 0x000A402C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845955, XrefRangeEnd = 845957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double GetTime_Injected(ref PlayableHandle _unity_self)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_GetTime_Injected_Private_Static_Double_byref_PlayableHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600331A RID: 13082 RVA: 0x000A5E80 File Offset: 0x000A4080
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845957, XrefRangeEnd = 845959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetTime_Injected(ref PlayableHandle _unity_self, double value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_SetTime_Injected_Private_Static_Void_byref_PlayableHandle_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600331B RID: 13083 RVA: 0x000A5EDC File Offset: 0x000A40DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845959, XrefRangeEnd = 845961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsDone_Injected(ref PlayableHandle _unity_self)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_IsDone_Injected_Private_Static_Boolean_byref_PlayableHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600331C RID: 13084 RVA: 0x000A5F30 File Offset: 0x000A4130
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845961, XrefRangeEnd = 845963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double GetDuration_Injected(ref PlayableHandle _unity_self)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_GetDuration_Injected_Private_Static_Double_byref_PlayableHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600331D RID: 13085 RVA: 0x000A5F84 File Offset: 0x000A4184
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845963, XrefRangeEnd = 845965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetDuration_Injected(ref PlayableHandle _unity_self, double value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_SetDuration_Injected_Private_Static_Void_byref_PlayableHandle_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600331E RID: 13086 RVA: 0x000A5FE0 File Offset: 0x000A41E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845965, XrefRangeEnd = 845967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetPropagateSetTime_Injected(ref PlayableHandle _unity_self, bool value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_SetPropagateSetTime_Injected_Private_Static_Void_byref_PlayableHandle_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600331F RID: 13087 RVA: 0x000A603C File Offset: 0x000A423C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845967, XrefRangeEnd = 845969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetInputCount_Injected(ref PlayableHandle _unity_self)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_GetInputCount_Injected_Private_Static_Int32_byref_PlayableHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003320 RID: 13088 RVA: 0x000A6090 File Offset: 0x000A4290
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845969, XrefRangeEnd = 845971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetInputCount_Injected(ref PlayableHandle _unity_self, int value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_SetInputCount_Injected_Private_Static_Void_byref_PlayableHandle_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003321 RID: 13089 RVA: 0x000A60EC File Offset: 0x000A42EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845971, XrefRangeEnd = 845973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetInputWeight_Injected(ref PlayableHandle _unity_self, ref PlayableHandle input, float weight)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &input;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weight;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_SetInputWeight_Injected_Private_Static_Void_byref_PlayableHandle_byref_PlayableHandle_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003322 RID: 13090 RVA: 0x000A615C File Offset: 0x000A435C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845973, XrefRangeEnd = 845975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetTraversalMode_Injected(ref PlayableHandle _unity_self, PlayableTraversalMode mode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_SetTraversalMode_Injected_Private_Static_Void_byref_PlayableHandle_PlayableTraversalMode_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003323 RID: 13091 RVA: 0x000A61B8 File Offset: 0x000A43B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845975, XrefRangeEnd = 845977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DirectorWrapMode GetTimeWrapMode_Injected(ref PlayableHandle _unity_self)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_GetTimeWrapMode_Injected_Private_Static_DirectorWrapMode_byref_PlayableHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003324 RID: 13092 RVA: 0x000A620C File Offset: 0x000A440C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845977, XrefRangeEnd = 845979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetTimeWrapMode_Injected(ref PlayableHandle _unity_self, DirectorWrapMode mode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_SetTimeWrapMode_Injected_Private_Static_Void_byref_PlayableHandle_DirectorWrapMode_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003325 RID: 13093 RVA: 0x000A6268 File Offset: 0x000A4468
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845979, XrefRangeEnd = 845981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object GetScriptInstance_Injected(ref PlayableHandle _unity_self)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_GetScriptInstance_Injected_Private_Static_Object_byref_PlayableHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06003326 RID: 13094 RVA: 0x000A62C4 File Offset: 0x000A44C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845981, XrefRangeEnd = 845983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetInputHandle_Injected(ref PlayableHandle _unity_self, int index, out PlayableHandle ret)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_GetInputHandle_Injected_Private_Static_Void_byref_PlayableHandle_Int32_byref_PlayableHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003327 RID: 13095 RVA: 0x000A6334 File Offset: 0x000A4534
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845983, XrefRangeEnd = 845985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetInputWeightFromIndex_Injected(ref PlayableHandle _unity_self, int index, float weight)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weight;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_SetInputWeightFromIndex_Injected_Private_Static_Void_byref_PlayableHandle_Int32_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003328 RID: 13096 RVA: 0x000A63A0 File Offset: 0x000A45A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845985, XrefRangeEnd = 845987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float GetInputWeightFromIndex_Injected(ref PlayableHandle _unity_self, int index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableHandle.NativeMethodInfoPtr_GetInputWeightFromIndex_Injected_Private_Static_Single_byref_PlayableHandle_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003329 RID: 13097 RVA: 0x000A6408 File Offset: 0x000A4608
		// Note: this type is marked as 'beforefieldinit'.
		static PlayableHandle()
		{
			Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Playables", "PlayableHandle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr);
			PlayableHandle.NativeFieldInfoPtr_m_Handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, "m_Handle");
			PlayableHandle.NativeFieldInfoPtr_m_Version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, "m_Version");
			PlayableHandle.NativeFieldInfoPtr_m_Null = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, "m_Null");
			PlayableHandle.NativeMethodInfoPtr_GetObject_Internal_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667058);
			PlayableHandle.NativeMethodInfoPtr_IsPlayableOfType_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667059);
			PlayableHandle.NativeMethodInfoPtr_get_Null_Public_Static_get_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667060);
			PlayableHandle.NativeMethodInfoPtr_GetInput_Internal_Playable_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667061);
			PlayableHandle.NativeMethodInfoPtr_SetInputWeight_Internal_Boolean_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667062);
			PlayableHandle.NativeMethodInfoPtr_GetInputWeight_Internal_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667063);
			PlayableHandle.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_PlayableHandle_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667064);
			PlayableHandle.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667065);
			PlayableHandle.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667066);
			PlayableHandle.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667067);
			PlayableHandle.NativeMethodInfoPtr_CompareVersion_Internal_Static_Boolean_PlayableHandle_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667068);
			PlayableHandle.NativeMethodInfoPtr_CheckInputBounds_Internal_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667069);
			PlayableHandle.NativeMethodInfoPtr_CheckInputBounds_Internal_Boolean_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667070);
			PlayableHandle.NativeMethodInfoPtr_IsValid_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667071);
			PlayableHandle.NativeMethodInfoPtr_GetPlayableType_Internal_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667072);
			PlayableHandle.NativeMethodInfoPtr_SetScriptInstance_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667073);
			PlayableHandle.NativeMethodInfoPtr_GetPlayState_Internal_PlayState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667074);
			PlayableHandle.NativeMethodInfoPtr_Play_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667075);
			PlayableHandle.NativeMethodInfoPtr_Pause_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667076);
			PlayableHandle.NativeMethodInfoPtr_SetSpeed_Internal_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667077);
			PlayableHandle.NativeMethodInfoPtr_GetTime_Internal_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667078);
			PlayableHandle.NativeMethodInfoPtr_SetTime_Internal_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667079);
			PlayableHandle.NativeMethodInfoPtr_IsDone_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667080);
			PlayableHandle.NativeMethodInfoPtr_GetDuration_Internal_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667081);
			PlayableHandle.NativeMethodInfoPtr_SetDuration_Internal_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667082);
			PlayableHandle.NativeMethodInfoPtr_SetPropagateSetTime_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667083);
			PlayableHandle.NativeMethodInfoPtr_GetInputCount_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667084);
			PlayableHandle.NativeMethodInfoPtr_SetInputCount_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667085);
			PlayableHandle.NativeMethodInfoPtr_SetInputWeight_Internal_Void_PlayableHandle_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667086);
			PlayableHandle.NativeMethodInfoPtr_SetTraversalMode_Internal_Void_PlayableTraversalMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667087);
			PlayableHandle.NativeMethodInfoPtr_GetTimeWrapMode_Internal_DirectorWrapMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667088);
			PlayableHandle.NativeMethodInfoPtr_SetTimeWrapMode_Internal_Void_DirectorWrapMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667089);
			PlayableHandle.NativeMethodInfoPtr_GetScriptInstance_Private_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667090);
			PlayableHandle.NativeMethodInfoPtr_GetInputHandle_Private_PlayableHandle_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667091);
			PlayableHandle.NativeMethodInfoPtr_SetInputWeightFromIndex_Private_Void_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667092);
			PlayableHandle.NativeMethodInfoPtr_GetInputWeightFromIndex_Private_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667093);
			PlayableHandle.NativeMethodInfoPtr_IsValid_Injected_Private_Static_Boolean_byref_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667095);
			PlayableHandle.NativeMethodInfoPtr_GetPlayableType_Injected_Private_Static_Type_byref_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667096);
			PlayableHandle.NativeMethodInfoPtr_SetScriptInstance_Injected_Private_Static_Void_byref_PlayableHandle_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667097);
			PlayableHandle.NativeMethodInfoPtr_GetPlayState_Injected_Private_Static_PlayState_byref_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667098);
			PlayableHandle.NativeMethodInfoPtr_Play_Injected_Private_Static_Void_byref_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667099);
			PlayableHandle.NativeMethodInfoPtr_Pause_Injected_Private_Static_Void_byref_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667100);
			PlayableHandle.NativeMethodInfoPtr_SetSpeed_Injected_Private_Static_Void_byref_PlayableHandle_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667101);
			PlayableHandle.NativeMethodInfoPtr_GetTime_Injected_Private_Static_Double_byref_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667102);
			PlayableHandle.NativeMethodInfoPtr_SetTime_Injected_Private_Static_Void_byref_PlayableHandle_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667103);
			PlayableHandle.NativeMethodInfoPtr_IsDone_Injected_Private_Static_Boolean_byref_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667104);
			PlayableHandle.NativeMethodInfoPtr_GetDuration_Injected_Private_Static_Double_byref_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667105);
			PlayableHandle.NativeMethodInfoPtr_SetDuration_Injected_Private_Static_Void_byref_PlayableHandle_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667106);
			PlayableHandle.NativeMethodInfoPtr_SetPropagateSetTime_Injected_Private_Static_Void_byref_PlayableHandle_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667107);
			PlayableHandle.NativeMethodInfoPtr_GetInputCount_Injected_Private_Static_Int32_byref_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667108);
			PlayableHandle.NativeMethodInfoPtr_SetInputCount_Injected_Private_Static_Void_byref_PlayableHandle_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667109);
			PlayableHandle.NativeMethodInfoPtr_SetInputWeight_Injected_Private_Static_Void_byref_PlayableHandle_byref_PlayableHandle_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667110);
			PlayableHandle.NativeMethodInfoPtr_SetTraversalMode_Injected_Private_Static_Void_byref_PlayableHandle_PlayableTraversalMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667111);
			PlayableHandle.NativeMethodInfoPtr_GetTimeWrapMode_Injected_Private_Static_DirectorWrapMode_byref_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667112);
			PlayableHandle.NativeMethodInfoPtr_SetTimeWrapMode_Injected_Private_Static_Void_byref_PlayableHandle_DirectorWrapMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667113);
			PlayableHandle.NativeMethodInfoPtr_GetScriptInstance_Injected_Private_Static_Object_byref_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667114);
			PlayableHandle.NativeMethodInfoPtr_GetInputHandle_Injected_Private_Static_Void_byref_PlayableHandle_Int32_byref_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667115);
			PlayableHandle.NativeMethodInfoPtr_SetInputWeightFromIndex_Injected_Private_Static_Void_byref_PlayableHandle_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667116);
			PlayableHandle.NativeMethodInfoPtr_GetInputWeightFromIndex_Injected_Private_Static_Single_byref_PlayableHandle_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, 100667117);
			PlayableHandle.IsNull_InjectedDelegateField = IL2CPP.ResolveICall<PlayableHandle.IsNull_InjectedDelegate>("UnityEngine.Playables.PlayableHandle::IsNull_Injected");
			PlayableHandle.GetJobType_InjectedDelegateField = IL2CPP.ResolveICall<PlayableHandle.GetJobType_InjectedDelegate>("UnityEngine.Playables.PlayableHandle::GetJobType_Injected");
			PlayableHandle.CanChangeInputs_InjectedDelegateField = IL2CPP.ResolveICall<PlayableHandle.CanChangeInputs_InjectedDelegate>("UnityEngine.Playables.PlayableHandle::CanChangeInputs_Injected");
			PlayableHandle.CanSetWeights_InjectedDelegateField = IL2CPP.ResolveICall<PlayableHandle.CanSetWeights_InjectedDelegate>("UnityEngine.Playables.PlayableHandle::CanSetWeights_Injected");
			PlayableHandle.CanDestroy_InjectedDelegateField = IL2CPP.ResolveICall<PlayableHandle.CanDestroy_InjectedDelegate>("UnityEngine.Playables.PlayableHandle::CanDestroy_Injected");
			PlayableHandle.GetSpeed_InjectedDelegateField = IL2CPP.ResolveICall<PlayableHandle.GetSpeed_InjectedDelegate>("UnityEngine.Playables.PlayableHandle::GetSpeed_Injected");
			PlayableHandle.SetDone_InjectedDelegateField = IL2CPP.ResolveICall<PlayableHandle.SetDone_InjectedDelegate>("UnityEngine.Playables.PlayableHandle::SetDone_Injected");
			PlayableHandle.GetPropagateSetTime_InjectedDelegateField = IL2CPP.ResolveICall<PlayableHandle.GetPropagateSetTime_InjectedDelegate>("UnityEngine.Playables.PlayableHandle::GetPropagateSetTime_Injected");
			PlayableHandle.GetGraph_InjectedDelegateField = IL2CPP.ResolveICall<PlayableHandle.GetGraph_InjectedDelegate>("UnityEngine.Playables.PlayableHandle::GetGraph_Injected");
			PlayableHandle.GetOutputCount_InjectedDelegateField = IL2CPP.ResolveICall<PlayableHandle.GetOutputCount_InjectedDelegate>("UnityEngine.Playables.PlayableHandle::GetOutputCount_Injected");
			PlayableHandle.SetOutputCount_InjectedDelegateField = IL2CPP.ResolveICall<PlayableHandle.SetOutputCount_InjectedDelegate>("UnityEngine.Playables.PlayableHandle::SetOutputCount_Injected");
			PlayableHandle.SetDelay_InjectedDelegateField = IL2CPP.ResolveICall<PlayableHandle.SetDelay_InjectedDelegate>("UnityEngine.Playables.PlayableHandle::SetDelay_Injected");
			PlayableHandle.GetDelay_InjectedDelegateField = IL2CPP.ResolveICall<PlayableHandle.GetDelay_InjectedDelegate>("UnityEngine.Playables.PlayableHandle::GetDelay_Injected");
			PlayableHandle.IsDelayed_InjectedDelegateField = IL2CPP.ResolveICall<PlayableHandle.IsDelayed_InjectedDelegate>("UnityEngine.Playables.PlayableHandle::IsDelayed_Injected");
			PlayableHandle.GetPreviousTime_InjectedDelegateField = IL2CPP.ResolveICall<PlayableHandle.GetPreviousTime_InjectedDelegate>("UnityEngine.Playables.PlayableHandle::GetPreviousTime_Injected");
			PlayableHandle.SetLeadTime_InjectedDelegateField = IL2CPP.ResolveICall<PlayableHandle.SetLeadTime_InjectedDelegate>("UnityEngine.Playables.PlayableHandle::SetLeadTime_Injected");
			PlayableHandle.GetLeadTime_InjectedDelegateField = IL2CPP.ResolveICall<PlayableHandle.GetLeadTime_InjectedDelegate>("UnityEngine.Playables.PlayableHandle::GetLeadTime_Injected");
			PlayableHandle.GetTraversalMode_InjectedDelegateField = IL2CPP.ResolveICall<PlayableHandle.GetTraversalMode_InjectedDelegate>("UnityEngine.Playables.PlayableHandle::GetTraversalMode_Injected");
			PlayableHandle.GetJobData_InjectedDelegateField = IL2CPP.ResolveICall<PlayableHandle.GetJobData_InjectedDelegate>("UnityEngine.Playables.PlayableHandle::GetJobData_Injected");
			PlayableHandle.GetOutputHandle_InjectedDelegateField = IL2CPP.ResolveICall<PlayableHandle.GetOutputHandle_InjectedDelegate>("UnityEngine.Playables.PlayableHandle::GetOutputHandle_Injected");
		}

		// Token: 0x0600332A RID: 13098 RVA: 0x000A6A3C File Offset: 0x000A4C3C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr, ref this));
		}

		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x0600332B RID: 13099 RVA: 0x000A6A50 File Offset: 0x000A4C50
		// (set) Token: 0x0600332C RID: 13100 RVA: 0x000A6A6E File Offset: 0x000A4C6E
		public unsafe static PlayableHandle m_Null
		{
			get
			{
				PlayableHandle playableHandle;
				IL2CPP.il2cpp_field_static_get_value(PlayableHandle.NativeFieldInfoPtr_m_Null, (void*)(&playableHandle));
				return playableHandle;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PlayableHandle.NativeFieldInfoPtr_m_Null, (void*)(&value));
			}
		}

		// Token: 0x0600332D RID: 13101 RVA: 0x000A6A80 File Offset: 0x000A4C80
		public Playable GetOutput(int outputPort)
		{
			return new Playable(this.GetOutputHandle(outputPort));
		}

		// Token: 0x0600332E RID: 13102 RVA: 0x0000386C File Offset: 0x00001A6C
		public void Destroy()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600332F RID: 13103 RVA: 0x000A6AA0 File Offset: 0x000A4CA0
		public static bool operator !=(PlayableHandle x, PlayableHandle y)
		{
			return !PlayableHandle.CompareVersion(x, y);
		}

		// Token: 0x06003330 RID: 13104 RVA: 0x000A6ABC File Offset: 0x000A4CBC
		public bool IsNull()
		{
			return PlayableHandle.IsNull_Injected(ref this);
		}

		// Token: 0x06003331 RID: 13105 RVA: 0x000A6AC4 File Offset: 0x000A4CC4
		public Type GetJobType()
		{
			return PlayableHandle.GetJobType_Injected(ref this);
		}

		// Token: 0x06003332 RID: 13106 RVA: 0x000A6ACC File Offset: 0x000A4CCC
		public bool CanChangeInputs()
		{
			return PlayableHandle.CanChangeInputs_Injected(ref this);
		}

		// Token: 0x06003333 RID: 13107 RVA: 0x000A6AD4 File Offset: 0x000A4CD4
		public bool CanSetWeights()
		{
			return PlayableHandle.CanSetWeights_Injected(ref this);
		}

		// Token: 0x06003334 RID: 13108 RVA: 0x000A6ADC File Offset: 0x000A4CDC
		public bool CanDestroy()
		{
			return PlayableHandle.CanDestroy_Injected(ref this);
		}

		// Token: 0x06003335 RID: 13109 RVA: 0x000A6AE4 File Offset: 0x000A4CE4
		public double GetSpeed()
		{
			return PlayableHandle.GetSpeed_Injected(ref this);
		}

		// Token: 0x06003336 RID: 13110 RVA: 0x000A6AEC File Offset: 0x000A4CEC
		public void SetDone(bool value)
		{
			PlayableHandle.SetDone_Injected(ref this, value);
		}

		// Token: 0x06003337 RID: 13111 RVA: 0x000A6AF5 File Offset: 0x000A4CF5
		public bool GetPropagateSetTime()
		{
			return PlayableHandle.GetPropagateSetTime_Injected(ref this);
		}

		// Token: 0x06003338 RID: 13112 RVA: 0x000A6B00 File Offset: 0x000A4D00
		public PlayableGraph GetGraph()
		{
			PlayableGraph playableGraph;
			PlayableHandle.GetGraph_Injected(ref this, out playableGraph);
			return playableGraph;
		}

		// Token: 0x06003339 RID: 13113 RVA: 0x000A6B16 File Offset: 0x000A4D16
		public int GetOutputCount()
		{
			return PlayableHandle.GetOutputCount_Injected(ref this);
		}

		// Token: 0x0600333A RID: 13114 RVA: 0x000A6B1E File Offset: 0x000A4D1E
		public void SetOutputCount(int value)
		{
			PlayableHandle.SetOutputCount_Injected(ref this, value);
		}

		// Token: 0x0600333B RID: 13115 RVA: 0x000A6B27 File Offset: 0x000A4D27
		public void SetDelay(double delay)
		{
			PlayableHandle.SetDelay_Injected(ref this, delay);
		}

		// Token: 0x0600333C RID: 13116 RVA: 0x000A6B30 File Offset: 0x000A4D30
		public double GetDelay()
		{
			return PlayableHandle.GetDelay_Injected(ref this);
		}

		// Token: 0x0600333D RID: 13117 RVA: 0x000A6B38 File Offset: 0x000A4D38
		public bool IsDelayed()
		{
			return PlayableHandle.IsDelayed_Injected(ref this);
		}

		// Token: 0x0600333E RID: 13118 RVA: 0x000A6B40 File Offset: 0x000A4D40
		public double GetPreviousTime()
		{
			return PlayableHandle.GetPreviousTime_Injected(ref this);
		}

		// Token: 0x0600333F RID: 13119 RVA: 0x000A6B48 File Offset: 0x000A4D48
		public void SetLeadTime(float value)
		{
			PlayableHandle.SetLeadTime_Injected(ref this, value);
		}

		// Token: 0x06003340 RID: 13120 RVA: 0x000A6B51 File Offset: 0x000A4D51
		public float GetLeadTime()
		{
			return PlayableHandle.GetLeadTime_Injected(ref this);
		}

		// Token: 0x06003341 RID: 13121 RVA: 0x000A6B59 File Offset: 0x000A4D59
		public PlayableTraversalMode GetTraversalMode()
		{
			return PlayableHandle.GetTraversalMode_Injected(ref this);
		}

		// Token: 0x06003342 RID: 13122 RVA: 0x000A6B61 File Offset: 0x000A4D61
		public IntPtr GetJobData()
		{
			return PlayableHandle.GetJobData_Injected(ref this);
		}

		// Token: 0x06003343 RID: 13123 RVA: 0x000A6B6C File Offset: 0x000A4D6C
		public PlayableHandle GetOutputHandle(int index)
		{
			PlayableHandle playableHandle;
			PlayableHandle.GetOutputHandle_Injected(ref this, index, out playableHandle);
			return playableHandle;
		}

		// Token: 0x06003344 RID: 13124 RVA: 0x000A6B83 File Offset: 0x000A4D83
		public static bool IsNull_Injected(ref PlayableHandle _unity_self)
		{
			return PlayableHandle.IsNull_InjectedDelegateField(ref _unity_self);
		}

		// Token: 0x06003345 RID: 13125 RVA: 0x000A6B94 File Offset: 0x000A4D94
		public static Type GetJobType_Injected(ref PlayableHandle _unity_self)
		{
			IntPtr intPtr = PlayableHandle.GetJobType_InjectedDelegateField(ref _unity_self);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
		}

		// Token: 0x06003346 RID: 13126 RVA: 0x000A6BC7 File Offset: 0x000A4DC7
		public static bool CanChangeInputs_Injected(ref PlayableHandle _unity_self)
		{
			return PlayableHandle.CanChangeInputs_InjectedDelegateField(ref _unity_self);
		}

		// Token: 0x06003347 RID: 13127 RVA: 0x000A6BD7 File Offset: 0x000A4DD7
		public static bool CanSetWeights_Injected(ref PlayableHandle _unity_self)
		{
			return PlayableHandle.CanSetWeights_InjectedDelegateField(ref _unity_self);
		}

		// Token: 0x06003348 RID: 13128 RVA: 0x000A6BE7 File Offset: 0x000A4DE7
		public static bool CanDestroy_Injected(ref PlayableHandle _unity_self)
		{
			return PlayableHandle.CanDestroy_InjectedDelegateField(ref _unity_self);
		}

		// Token: 0x06003349 RID: 13129 RVA: 0x000A6BF7 File Offset: 0x000A4DF7
		public static double GetSpeed_Injected(ref PlayableHandle _unity_self)
		{
			return PlayableHandle.GetSpeed_InjectedDelegateField(ref _unity_self);
		}

		// Token: 0x0600334A RID: 13130 RVA: 0x000A6C07 File Offset: 0x000A4E07
		public static void SetDone_Injected(ref PlayableHandle _unity_self, bool value)
		{
			PlayableHandle.SetDone_InjectedDelegateField(ref _unity_self, value);
		}

		// Token: 0x0600334B RID: 13131 RVA: 0x000A6C1B File Offset: 0x000A4E1B
		public static bool GetPropagateSetTime_Injected(ref PlayableHandle _unity_self)
		{
			return PlayableHandle.GetPropagateSetTime_InjectedDelegateField(ref _unity_self);
		}

		// Token: 0x0600334C RID: 13132 RVA: 0x000A6C2B File Offset: 0x000A4E2B
		public static void GetGraph_Injected(ref PlayableHandle _unity_self, out PlayableGraph ret)
		{
			PlayableHandle.GetGraph_InjectedDelegateField(ref _unity_self, out ret);
		}

		// Token: 0x0600334D RID: 13133 RVA: 0x000A6C3F File Offset: 0x000A4E3F
		public static int GetOutputCount_Injected(ref PlayableHandle _unity_self)
		{
			return PlayableHandle.GetOutputCount_InjectedDelegateField(ref _unity_self);
		}

		// Token: 0x0600334E RID: 13134 RVA: 0x000A6C4F File Offset: 0x000A4E4F
		public static void SetOutputCount_Injected(ref PlayableHandle _unity_self, int value)
		{
			PlayableHandle.SetOutputCount_InjectedDelegateField(ref _unity_self, value);
		}

		// Token: 0x0600334F RID: 13135 RVA: 0x000A6C63 File Offset: 0x000A4E63
		public static void SetDelay_Injected(ref PlayableHandle _unity_self, double delay)
		{
			PlayableHandle.SetDelay_InjectedDelegateField(ref _unity_self, delay);
		}

		// Token: 0x06003350 RID: 13136 RVA: 0x000A6C77 File Offset: 0x000A4E77
		public static double GetDelay_Injected(ref PlayableHandle _unity_self)
		{
			return PlayableHandle.GetDelay_InjectedDelegateField(ref _unity_self);
		}

		// Token: 0x06003351 RID: 13137 RVA: 0x000A6C87 File Offset: 0x000A4E87
		public static bool IsDelayed_Injected(ref PlayableHandle _unity_self)
		{
			return PlayableHandle.IsDelayed_InjectedDelegateField(ref _unity_self);
		}

		// Token: 0x06003352 RID: 13138 RVA: 0x000A6C97 File Offset: 0x000A4E97
		public static double GetPreviousTime_Injected(ref PlayableHandle _unity_self)
		{
			return PlayableHandle.GetPreviousTime_InjectedDelegateField(ref _unity_self);
		}

		// Token: 0x06003353 RID: 13139 RVA: 0x000A6CA7 File Offset: 0x000A4EA7
		public static void SetLeadTime_Injected(ref PlayableHandle _unity_self, float value)
		{
			PlayableHandle.SetLeadTime_InjectedDelegateField(ref _unity_self, value);
		}

		// Token: 0x06003354 RID: 13140 RVA: 0x000A6CBB File Offset: 0x000A4EBB
		public static float GetLeadTime_Injected(ref PlayableHandle _unity_self)
		{
			return PlayableHandle.GetLeadTime_InjectedDelegateField(ref _unity_self);
		}

		// Token: 0x06003355 RID: 13141 RVA: 0x000A6CCB File Offset: 0x000A4ECB
		public static PlayableTraversalMode GetTraversalMode_Injected(ref PlayableHandle _unity_self)
		{
			return PlayableHandle.GetTraversalMode_InjectedDelegateField(ref _unity_self);
		}

		// Token: 0x06003356 RID: 13142 RVA: 0x000A6CDB File Offset: 0x000A4EDB
		public static IntPtr GetJobData_Injected(ref PlayableHandle _unity_self)
		{
			return PlayableHandle.GetJobData_InjectedDelegateField(ref _unity_self);
		}

		// Token: 0x06003357 RID: 13143 RVA: 0x000A6CEB File Offset: 0x000A4EEB
		public static void GetOutputHandle_Injected(ref PlayableHandle _unity_self, int index, out PlayableHandle ret)
		{
			PlayableHandle.GetOutputHandle_InjectedDelegateField(ref _unity_self, index, out ret);
		}

		// Token: 0x04002054 RID: 8276
		private static readonly IntPtr NativeFieldInfoPtr_m_Handle;

		// Token: 0x04002055 RID: 8277
		private static readonly IntPtr NativeFieldInfoPtr_m_Version;

		// Token: 0x04002056 RID: 8278
		private static readonly IntPtr NativeFieldInfoPtr_m_Null;

		// Token: 0x04002057 RID: 8279
		private static readonly IntPtr NativeMethodInfoPtr_GetObject_Internal_T_0;

		// Token: 0x04002058 RID: 8280
		private static readonly IntPtr NativeMethodInfoPtr_IsPlayableOfType_Internal_Boolean_0;

		// Token: 0x04002059 RID: 8281
		private static readonly IntPtr NativeMethodInfoPtr_get_Null_Public_Static_get_PlayableHandle_0;

		// Token: 0x0400205A RID: 8282
		private static readonly IntPtr NativeMethodInfoPtr_GetInput_Internal_Playable_Int32_0;

		// Token: 0x0400205B RID: 8283
		private static readonly IntPtr NativeMethodInfoPtr_SetInputWeight_Internal_Boolean_Int32_Single_0;

		// Token: 0x0400205C RID: 8284
		private static readonly IntPtr NativeMethodInfoPtr_GetInputWeight_Internal_Single_Int32_0;

		// Token: 0x0400205D RID: 8285
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_PlayableHandle_PlayableHandle_0;

		// Token: 0x0400205E RID: 8286
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x0400205F RID: 8287
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_PlayableHandle_0;

		// Token: 0x04002060 RID: 8288
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04002061 RID: 8289
		private static readonly IntPtr NativeMethodInfoPtr_CompareVersion_Internal_Static_Boolean_PlayableHandle_PlayableHandle_0;

		// Token: 0x04002062 RID: 8290
		private static readonly IntPtr NativeMethodInfoPtr_CheckInputBounds_Internal_Boolean_Int32_0;

		// Token: 0x04002063 RID: 8291
		private static readonly IntPtr NativeMethodInfoPtr_CheckInputBounds_Internal_Boolean_Int32_Boolean_0;

		// Token: 0x04002064 RID: 8292
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Internal_Boolean_0;

		// Token: 0x04002065 RID: 8293
		private static readonly IntPtr NativeMethodInfoPtr_GetPlayableType_Internal_Type_0;

		// Token: 0x04002066 RID: 8294
		private static readonly IntPtr NativeMethodInfoPtr_SetScriptInstance_Internal_Void_Object_0;

		// Token: 0x04002067 RID: 8295
		private static readonly IntPtr NativeMethodInfoPtr_GetPlayState_Internal_PlayState_0;

		// Token: 0x04002068 RID: 8296
		private static readonly IntPtr NativeMethodInfoPtr_Play_Internal_Void_0;

		// Token: 0x04002069 RID: 8297
		private static readonly IntPtr NativeMethodInfoPtr_Pause_Internal_Void_0;

		// Token: 0x0400206A RID: 8298
		private static readonly IntPtr NativeMethodInfoPtr_SetSpeed_Internal_Void_Double_0;

		// Token: 0x0400206B RID: 8299
		private static readonly IntPtr NativeMethodInfoPtr_GetTime_Internal_Double_0;

		// Token: 0x0400206C RID: 8300
		private static readonly IntPtr NativeMethodInfoPtr_SetTime_Internal_Void_Double_0;

		// Token: 0x0400206D RID: 8301
		private static readonly IntPtr NativeMethodInfoPtr_IsDone_Internal_Boolean_0;

		// Token: 0x0400206E RID: 8302
		private static readonly IntPtr NativeMethodInfoPtr_GetDuration_Internal_Double_0;

		// Token: 0x0400206F RID: 8303
		private static readonly IntPtr NativeMethodInfoPtr_SetDuration_Internal_Void_Double_0;

		// Token: 0x04002070 RID: 8304
		private static readonly IntPtr NativeMethodInfoPtr_SetPropagateSetTime_Internal_Void_Boolean_0;

		// Token: 0x04002071 RID: 8305
		private static readonly IntPtr NativeMethodInfoPtr_GetInputCount_Internal_Int32_0;

		// Token: 0x04002072 RID: 8306
		private static readonly IntPtr NativeMethodInfoPtr_SetInputCount_Internal_Void_Int32_0;

		// Token: 0x04002073 RID: 8307
		private static readonly IntPtr NativeMethodInfoPtr_SetInputWeight_Internal_Void_PlayableHandle_Single_0;

		// Token: 0x04002074 RID: 8308
		private static readonly IntPtr NativeMethodInfoPtr_SetTraversalMode_Internal_Void_PlayableTraversalMode_0;

		// Token: 0x04002075 RID: 8309
		private static readonly IntPtr NativeMethodInfoPtr_GetTimeWrapMode_Internal_DirectorWrapMode_0;

		// Token: 0x04002076 RID: 8310
		private static readonly IntPtr NativeMethodInfoPtr_SetTimeWrapMode_Internal_Void_DirectorWrapMode_0;

		// Token: 0x04002077 RID: 8311
		private static readonly IntPtr NativeMethodInfoPtr_GetScriptInstance_Private_Object_0;

		// Token: 0x04002078 RID: 8312
		private static readonly IntPtr NativeMethodInfoPtr_GetInputHandle_Private_PlayableHandle_Int32_0;

		// Token: 0x04002079 RID: 8313
		private static readonly IntPtr NativeMethodInfoPtr_SetInputWeightFromIndex_Private_Void_Int32_Single_0;

		// Token: 0x0400207A RID: 8314
		private static readonly IntPtr NativeMethodInfoPtr_GetInputWeightFromIndex_Private_Single_Int32_0;

		// Token: 0x0400207B RID: 8315
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Injected_Private_Static_Boolean_byref_PlayableHandle_0;

		// Token: 0x0400207C RID: 8316
		private static readonly IntPtr NativeMethodInfoPtr_GetPlayableType_Injected_Private_Static_Type_byref_PlayableHandle_0;

		// Token: 0x0400207D RID: 8317
		private static readonly IntPtr NativeMethodInfoPtr_SetScriptInstance_Injected_Private_Static_Void_byref_PlayableHandle_Object_0;

		// Token: 0x0400207E RID: 8318
		private static readonly IntPtr NativeMethodInfoPtr_GetPlayState_Injected_Private_Static_PlayState_byref_PlayableHandle_0;

		// Token: 0x0400207F RID: 8319
		private static readonly IntPtr NativeMethodInfoPtr_Play_Injected_Private_Static_Void_byref_PlayableHandle_0;

		// Token: 0x04002080 RID: 8320
		private static readonly IntPtr NativeMethodInfoPtr_Pause_Injected_Private_Static_Void_byref_PlayableHandle_0;

		// Token: 0x04002081 RID: 8321
		private static readonly IntPtr NativeMethodInfoPtr_SetSpeed_Injected_Private_Static_Void_byref_PlayableHandle_Double_0;

		// Token: 0x04002082 RID: 8322
		private static readonly IntPtr NativeMethodInfoPtr_GetTime_Injected_Private_Static_Double_byref_PlayableHandle_0;

		// Token: 0x04002083 RID: 8323
		private static readonly IntPtr NativeMethodInfoPtr_SetTime_Injected_Private_Static_Void_byref_PlayableHandle_Double_0;

		// Token: 0x04002084 RID: 8324
		private static readonly IntPtr NativeMethodInfoPtr_IsDone_Injected_Private_Static_Boolean_byref_PlayableHandle_0;

		// Token: 0x04002085 RID: 8325
		private static readonly IntPtr NativeMethodInfoPtr_GetDuration_Injected_Private_Static_Double_byref_PlayableHandle_0;

		// Token: 0x04002086 RID: 8326
		private static readonly IntPtr NativeMethodInfoPtr_SetDuration_Injected_Private_Static_Void_byref_PlayableHandle_Double_0;

		// Token: 0x04002087 RID: 8327
		private static readonly IntPtr NativeMethodInfoPtr_SetPropagateSetTime_Injected_Private_Static_Void_byref_PlayableHandle_Boolean_0;

		// Token: 0x04002088 RID: 8328
		private static readonly IntPtr NativeMethodInfoPtr_GetInputCount_Injected_Private_Static_Int32_byref_PlayableHandle_0;

		// Token: 0x04002089 RID: 8329
		private static readonly IntPtr NativeMethodInfoPtr_SetInputCount_Injected_Private_Static_Void_byref_PlayableHandle_Int32_0;

		// Token: 0x0400208A RID: 8330
		private static readonly IntPtr NativeMethodInfoPtr_SetInputWeight_Injected_Private_Static_Void_byref_PlayableHandle_byref_PlayableHandle_Single_0;

		// Token: 0x0400208B RID: 8331
		private static readonly IntPtr NativeMethodInfoPtr_SetTraversalMode_Injected_Private_Static_Void_byref_PlayableHandle_PlayableTraversalMode_0;

		// Token: 0x0400208C RID: 8332
		private static readonly IntPtr NativeMethodInfoPtr_GetTimeWrapMode_Injected_Private_Static_DirectorWrapMode_byref_PlayableHandle_0;

		// Token: 0x0400208D RID: 8333
		private static readonly IntPtr NativeMethodInfoPtr_SetTimeWrapMode_Injected_Private_Static_Void_byref_PlayableHandle_DirectorWrapMode_0;

		// Token: 0x0400208E RID: 8334
		private static readonly IntPtr NativeMethodInfoPtr_GetScriptInstance_Injected_Private_Static_Object_byref_PlayableHandle_0;

		// Token: 0x0400208F RID: 8335
		private static readonly IntPtr NativeMethodInfoPtr_GetInputHandle_Injected_Private_Static_Void_byref_PlayableHandle_Int32_byref_PlayableHandle_0;

		// Token: 0x04002090 RID: 8336
		private static readonly IntPtr NativeMethodInfoPtr_SetInputWeightFromIndex_Injected_Private_Static_Void_byref_PlayableHandle_Int32_Single_0;

		// Token: 0x04002091 RID: 8337
		private static readonly IntPtr NativeMethodInfoPtr_GetInputWeightFromIndex_Injected_Private_Static_Single_byref_PlayableHandle_Int32_0;

		// Token: 0x04002092 RID: 8338
		[FieldOffset(0)]
		public IntPtr m_Handle;

		// Token: 0x04002093 RID: 8339
		[FieldOffset(8)]
		public uint m_Version;

		// Token: 0x04002094 RID: 8340
		private static readonly PlayableHandle.IsNull_InjectedDelegate IsNull_InjectedDelegateField;

		// Token: 0x04002095 RID: 8341
		private static readonly PlayableHandle.GetJobType_InjectedDelegate GetJobType_InjectedDelegateField;

		// Token: 0x04002096 RID: 8342
		private static readonly PlayableHandle.CanChangeInputs_InjectedDelegate CanChangeInputs_InjectedDelegateField;

		// Token: 0x04002097 RID: 8343
		private static readonly PlayableHandle.CanSetWeights_InjectedDelegate CanSetWeights_InjectedDelegateField;

		// Token: 0x04002098 RID: 8344
		private static readonly PlayableHandle.CanDestroy_InjectedDelegate CanDestroy_InjectedDelegateField;

		// Token: 0x04002099 RID: 8345
		private static readonly PlayableHandle.GetSpeed_InjectedDelegate GetSpeed_InjectedDelegateField;

		// Token: 0x0400209A RID: 8346
		private static readonly PlayableHandle.SetDone_InjectedDelegate SetDone_InjectedDelegateField;

		// Token: 0x0400209B RID: 8347
		private static readonly PlayableHandle.GetPropagateSetTime_InjectedDelegate GetPropagateSetTime_InjectedDelegateField;

		// Token: 0x0400209C RID: 8348
		private static readonly PlayableHandle.GetGraph_InjectedDelegate GetGraph_InjectedDelegateField;

		// Token: 0x0400209D RID: 8349
		private static readonly PlayableHandle.GetOutputCount_InjectedDelegate GetOutputCount_InjectedDelegateField;

		// Token: 0x0400209E RID: 8350
		private static readonly PlayableHandle.SetOutputCount_InjectedDelegate SetOutputCount_InjectedDelegateField;

		// Token: 0x0400209F RID: 8351
		private static readonly PlayableHandle.SetDelay_InjectedDelegate SetDelay_InjectedDelegateField;

		// Token: 0x040020A0 RID: 8352
		private static readonly PlayableHandle.GetDelay_InjectedDelegate GetDelay_InjectedDelegateField;

		// Token: 0x040020A1 RID: 8353
		private static readonly PlayableHandle.IsDelayed_InjectedDelegate IsDelayed_InjectedDelegateField;

		// Token: 0x040020A2 RID: 8354
		private static readonly PlayableHandle.GetPreviousTime_InjectedDelegate GetPreviousTime_InjectedDelegateField;

		// Token: 0x040020A3 RID: 8355
		private static readonly PlayableHandle.SetLeadTime_InjectedDelegate SetLeadTime_InjectedDelegateField;

		// Token: 0x040020A4 RID: 8356
		private static readonly PlayableHandle.GetLeadTime_InjectedDelegate GetLeadTime_InjectedDelegateField;

		// Token: 0x040020A5 RID: 8357
		private static readonly PlayableHandle.GetTraversalMode_InjectedDelegate GetTraversalMode_InjectedDelegateField;

		// Token: 0x040020A6 RID: 8358
		private static readonly PlayableHandle.GetJobData_InjectedDelegate GetJobData_InjectedDelegateField;

		// Token: 0x040020A7 RID: 8359
		private static readonly PlayableHandle.GetOutputHandle_InjectedDelegate GetOutputHandle_InjectedDelegateField;

		// Token: 0x02000960 RID: 2400
		private sealed class MethodInfoStoreGeneric_GetObject_Internal_T_0<T>
		{
			// Token: 0x040020A8 RID: 8360
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PlayableHandle.NativeMethodInfoPtr_GetObject_Internal_T_0, Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000961 RID: 2401
		private sealed class MethodInfoStoreGeneric_IsPlayableOfType_Internal_Boolean_0<T>
		{
			// Token: 0x040020A9 RID: 8361
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PlayableHandle.NativeMethodInfoPtr_IsPlayableOfType_Internal_Boolean_0, Il2CppClassPointerStore<PlayableHandle>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000962 RID: 2402
		// (Invoke) Token: 0x0600335B RID: 13147
		private delegate bool IsNull_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x02000963 RID: 2403
		// (Invoke) Token: 0x0600335D RID: 13149
		private delegate IntPtr GetJobType_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x02000964 RID: 2404
		// (Invoke) Token: 0x0600335F RID: 13151
		private delegate bool CanChangeInputs_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x02000965 RID: 2405
		// (Invoke) Token: 0x06003361 RID: 13153
		private delegate bool CanSetWeights_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x02000966 RID: 2406
		// (Invoke) Token: 0x06003363 RID: 13155
		private delegate bool CanDestroy_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x02000967 RID: 2407
		// (Invoke) Token: 0x06003365 RID: 13157
		private delegate double GetSpeed_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x02000968 RID: 2408
		// (Invoke) Token: 0x06003367 RID: 13159
		private delegate void SetDone_InjectedDelegate(IntPtr _unity_self, bool value);

		// Token: 0x02000969 RID: 2409
		// (Invoke) Token: 0x06003369 RID: 13161
		private delegate bool GetPropagateSetTime_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x0200096A RID: 2410
		// (Invoke) Token: 0x0600336B RID: 13163
		private delegate void GetGraph_InjectedDelegate(IntPtr _unity_self, [Out] IntPtr ret);

		// Token: 0x0200096B RID: 2411
		// (Invoke) Token: 0x0600336D RID: 13165
		private delegate int GetOutputCount_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x0200096C RID: 2412
		// (Invoke) Token: 0x0600336F RID: 13167
		private delegate void SetOutputCount_InjectedDelegate(IntPtr _unity_self, int value);

		// Token: 0x0200096D RID: 2413
		// (Invoke) Token: 0x06003371 RID: 13169
		private delegate void SetDelay_InjectedDelegate(IntPtr _unity_self, double delay);

		// Token: 0x0200096E RID: 2414
		// (Invoke) Token: 0x06003373 RID: 13171
		private delegate double GetDelay_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x0200096F RID: 2415
		// (Invoke) Token: 0x06003375 RID: 13173
		private delegate bool IsDelayed_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x02000970 RID: 2416
		// (Invoke) Token: 0x06003377 RID: 13175
		private delegate double GetPreviousTime_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x02000971 RID: 2417
		// (Invoke) Token: 0x06003379 RID: 13177
		private delegate void SetLeadTime_InjectedDelegate(IntPtr _unity_self, float value);

		// Token: 0x02000972 RID: 2418
		// (Invoke) Token: 0x0600337B RID: 13179
		private delegate float GetLeadTime_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x02000973 RID: 2419
		// (Invoke) Token: 0x0600337D RID: 13181
		private delegate PlayableTraversalMode GetTraversalMode_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x02000974 RID: 2420
		// (Invoke) Token: 0x0600337F RID: 13183
		private delegate IntPtr GetJobData_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x02000975 RID: 2421
		// (Invoke) Token: 0x06003381 RID: 13185
		private delegate void GetOutputHandle_InjectedDelegate(IntPtr _unity_self, int index, [Out] IntPtr ret);
	}
}

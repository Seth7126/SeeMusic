using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Globalization;

namespace Il2CppSystem.Text.RegularExpressions
{
	// Token: 0x020000F2 RID: 242
	public sealed class RegexInterpreter : RegexRunner
	{
		// Token: 0x06000BFF RID: 3071 RVA: 0x0003DA2C File Offset: 0x0003BC2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 575508, XrefRangeEnd = 575511, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexInterpreter(RegexCode code, CultureInfo culture)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(code);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(culture);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexInterpreter.NativeMethodInfoPtr__ctor_Public_Void_RegexCode_CultureInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C00 RID: 3072 RVA: 0x0003DAA8 File Offset: 0x0003BCA8
		[CallerCount(0)]
		public unsafe override void InitTrackCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexInterpreter.NativeMethodInfoPtr_InitTrackCount_Protected_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C01 RID: 3073 RVA: 0x0003DAEC File Offset: 0x0003BCEC
		[CallerCount(0)]
		public unsafe void Advance(int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexInterpreter.NativeMethodInfoPtr_Advance_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C02 RID: 3074 RVA: 0x0003DB40 File Offset: 0x0003BD40
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 575512, RefRangeEnd = 575519, XrefRangeStart = 575511, XrefRangeEnd = 575512, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Goto(int newpos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref newpos;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexInterpreter.NativeMethodInfoPtr_Goto_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C03 RID: 3075 RVA: 0x0003DB94 File Offset: 0x0003BD94
		[CallerCount(0)]
		public unsafe void Textto(int newpos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref newpos;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexInterpreter.NativeMethodInfoPtr_Textto_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C04 RID: 3076 RVA: 0x0003DBE8 File Offset: 0x0003BDE8
		[CallerCount(0)]
		public unsafe void Trackto(int newpos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref newpos;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexInterpreter.NativeMethodInfoPtr_Trackto_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C05 RID: 3077 RVA: 0x0003DC3C File Offset: 0x0003BE3C
		[CallerCount(0)]
		public unsafe int Textstart()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexInterpreter.NativeMethodInfoPtr_Textstart_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C06 RID: 3078 RVA: 0x0003DC8C File Offset: 0x0003BE8C
		[CallerCount(0)]
		public unsafe int Textpos()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexInterpreter.NativeMethodInfoPtr_Textpos_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C07 RID: 3079 RVA: 0x0003DCDC File Offset: 0x0003BEDC
		[CallerCount(0)]
		public unsafe int Trackpos()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexInterpreter.NativeMethodInfoPtr_Trackpos_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C08 RID: 3080 RVA: 0x0003DD2C File Offset: 0x0003BF2C
		[CallerCount(0)]
		public unsafe void TrackPush()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexInterpreter.NativeMethodInfoPtr_TrackPush_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x0003DD70 File Offset: 0x0003BF70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 575519, RefRangeEnd = 575520, XrefRangeStart = 575519, XrefRangeEnd = 575519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TrackPush(int I1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref I1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexInterpreter.NativeMethodInfoPtr_TrackPush_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C0A RID: 3082 RVA: 0x0003DDC4 File Offset: 0x0003BFC4
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 575520, RefRangeEnd = 575526, XrefRangeStart = 575520, XrefRangeEnd = 575520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TrackPush(int I1, int I2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref I1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref I2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexInterpreter.NativeMethodInfoPtr_TrackPush_Private_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C0B RID: 3083 RVA: 0x0003DE2C File Offset: 0x0003C02C
		[CallerCount(0)]
		public unsafe void TrackPush(int I1, int I2, int I3)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref I1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref I2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref I3;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexInterpreter.NativeMethodInfoPtr_TrackPush_Private_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x0003DEA8 File Offset: 0x0003C0A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 575526, RefRangeEnd = 575527, XrefRangeStart = 575526, XrefRangeEnd = 575526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TrackPush2(int I1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref I1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexInterpreter.NativeMethodInfoPtr_TrackPush2_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C0D RID: 3085 RVA: 0x0003DEFC File Offset: 0x0003C0FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 575527, RefRangeEnd = 575528, XrefRangeStart = 575527, XrefRangeEnd = 575527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TrackPush2(int I1, int I2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref I1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref I2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexInterpreter.NativeMethodInfoPtr_TrackPush2_Private_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C0E RID: 3086 RVA: 0x0003DF64 File Offset: 0x0003C164
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 575528, XrefRangeEnd = 575530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Backtrack()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexInterpreter.NativeMethodInfoPtr_Backtrack_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C0F RID: 3087 RVA: 0x0003DFA8 File Offset: 0x0003C1A8
		[CallerCount(0)]
		public unsafe void SetOperator(int op)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref op;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexInterpreter.NativeMethodInfoPtr_SetOperator_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C10 RID: 3088 RVA: 0x0003DFFC File Offset: 0x0003C1FC
		[CallerCount(0)]
		public unsafe void TrackPop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexInterpreter.NativeMethodInfoPtr_TrackPop_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C11 RID: 3089 RVA: 0x0003E040 File Offset: 0x0003C240
		[CallerCount(0)]
		public unsafe void TrackPop(int framesize)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref framesize;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexInterpreter.NativeMethodInfoPtr_TrackPop_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C12 RID: 3090 RVA: 0x0003E094 File Offset: 0x0003C294
		[CallerCount(0)]
		public unsafe int TrackPeek()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexInterpreter.NativeMethodInfoPtr_TrackPeek_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C13 RID: 3091 RVA: 0x0003E0E4 File Offset: 0x0003C2E4
		[CallerCount(0)]
		public unsafe int TrackPeek(int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexInterpreter.NativeMethodInfoPtr_TrackPeek_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C14 RID: 3092 RVA: 0x0003E148 File Offset: 0x0003C348
		[CallerCount(0)]
		public unsafe void StackPush(int I1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref I1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexInterpreter.NativeMethodInfoPtr_StackPush_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C15 RID: 3093 RVA: 0x0003E19C File Offset: 0x0003C39C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 575530, RefRangeEnd = 575532, XrefRangeStart = 575530, XrefRangeEnd = 575530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StackPush(int I1, int I2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref I1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref I2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexInterpreter.NativeMethodInfoPtr_StackPush_Private_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C16 RID: 3094 RVA: 0x0003E204 File Offset: 0x0003C404
		[CallerCount(0)]
		public unsafe void StackPop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexInterpreter.NativeMethodInfoPtr_StackPop_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C17 RID: 3095 RVA: 0x0003E248 File Offset: 0x0003C448
		[CallerCount(0)]
		public unsafe void StackPop(int framesize)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref framesize;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexInterpreter.NativeMethodInfoPtr_StackPop_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C18 RID: 3096 RVA: 0x0003E29C File Offset: 0x0003C49C
		[CallerCount(0)]
		public unsafe int StackPeek()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexInterpreter.NativeMethodInfoPtr_StackPeek_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C19 RID: 3097 RVA: 0x0003E2EC File Offset: 0x0003C4EC
		[CallerCount(0)]
		public unsafe int StackPeek(int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexInterpreter.NativeMethodInfoPtr_StackPeek_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C1A RID: 3098 RVA: 0x0003E350 File Offset: 0x0003C550
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 536295, RefRangeEnd = 536307, XrefRangeStart = 536295, XrefRangeEnd = 536307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Operator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexInterpreter.NativeMethodInfoPtr_Operator_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C1B RID: 3099 RVA: 0x0003E3A0 File Offset: 0x0003C5A0
		[CallerCount(0)]
		public unsafe int Operand(int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexInterpreter.NativeMethodInfoPtr_Operand_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C1C RID: 3100 RVA: 0x0003E404 File Offset: 0x0003C604
		[CallerCount(0)]
		public unsafe int Leftchars()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexInterpreter.NativeMethodInfoPtr_Leftchars_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C1D RID: 3101 RVA: 0x0003E454 File Offset: 0x0003C654
		[CallerCount(0)]
		public unsafe int Rightchars()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexInterpreter.NativeMethodInfoPtr_Rightchars_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C1E RID: 3102 RVA: 0x0003E4A4 File Offset: 0x0003C6A4
		[CallerCount(0)]
		public unsafe int Bump()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexInterpreter.NativeMethodInfoPtr_Bump_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C1F RID: 3103 RVA: 0x0003E4F4 File Offset: 0x0003C6F4
		[CallerCount(0)]
		public unsafe int Forwardchars()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexInterpreter.NativeMethodInfoPtr_Forwardchars_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C20 RID: 3104 RVA: 0x0003E544 File Offset: 0x0003C744
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 575534, RefRangeEnd = 575546, XrefRangeStart = 575532, XrefRangeEnd = 575534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe char Forwardcharnext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexInterpreter.NativeMethodInfoPtr_Forwardcharnext_Private_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C21 RID: 3105 RVA: 0x0003E594 File Offset: 0x0003C794
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 575549, RefRangeEnd = 575550, XrefRangeStart = 575546, XrefRangeEnd = 575549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Stringmatch(string str)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexInterpreter.NativeMethodInfoPtr_Stringmatch_Private_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C22 RID: 3106 RVA: 0x0003E5FC File Offset: 0x0003C7FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 575553, RefRangeEnd = 575554, XrefRangeStart = 575550, XrefRangeEnd = 575553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Refmatch(int index, int len)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref len;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexInterpreter.NativeMethodInfoPtr_Refmatch_Private_Boolean_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C23 RID: 3107 RVA: 0x0003E674 File Offset: 0x0003C874
		[CallerCount(0)]
		public unsafe void Backwardnext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexInterpreter.NativeMethodInfoPtr_Backwardnext_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C24 RID: 3108 RVA: 0x0003E6B8 File Offset: 0x0003C8B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 575554, XrefRangeEnd = 575556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe char CharAt(int j)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref j;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexInterpreter.NativeMethodInfoPtr_CharAt_Private_Char_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C25 RID: 3109 RVA: 0x0003E71C File Offset: 0x0003C91C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 575556, XrefRangeEnd = 575581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool FindFirstChar()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexInterpreter.NativeMethodInfoPtr_FindFirstChar_Protected_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C26 RID: 3110 RVA: 0x0003E76C File Offset: 0x0003C96C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 575581, XrefRangeEnd = 575731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Go()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexInterpreter.NativeMethodInfoPtr_Go_Protected_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C27 RID: 3111 RVA: 0x0003E7B0 File Offset: 0x0003C9B0
		// Note: this type is marked as 'beforefieldinit'.
		static RegexInterpreter()
		{
			Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Text.RegularExpressions", "RegexInterpreter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr);
			RegexInterpreter.NativeFieldInfoPtr__code = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, "_code");
			RegexInterpreter.NativeFieldInfoPtr__culture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, "_culture");
			RegexInterpreter.NativeFieldInfoPtr__operator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, "_operator");
			RegexInterpreter.NativeFieldInfoPtr__codepos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, "_codepos");
			RegexInterpreter.NativeFieldInfoPtr__rightToLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, "_rightToLeft");
			RegexInterpreter.NativeFieldInfoPtr__caseInsensitive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, "_caseInsensitive");
			RegexInterpreter.NativeMethodInfoPtr__ctor_Public_Void_RegexCode_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, 100664714);
			RegexInterpreter.NativeMethodInfoPtr_InitTrackCount_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, 100664715);
			RegexInterpreter.NativeMethodInfoPtr_Advance_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, 100664716);
			RegexInterpreter.NativeMethodInfoPtr_Goto_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, 100664717);
			RegexInterpreter.NativeMethodInfoPtr_Textto_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, 100664718);
			RegexInterpreter.NativeMethodInfoPtr_Trackto_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, 100664719);
			RegexInterpreter.NativeMethodInfoPtr_Textstart_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, 100664720);
			RegexInterpreter.NativeMethodInfoPtr_Textpos_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, 100664721);
			RegexInterpreter.NativeMethodInfoPtr_Trackpos_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, 100664722);
			RegexInterpreter.NativeMethodInfoPtr_TrackPush_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, 100664723);
			RegexInterpreter.NativeMethodInfoPtr_TrackPush_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, 100664724);
			RegexInterpreter.NativeMethodInfoPtr_TrackPush_Private_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, 100664725);
			RegexInterpreter.NativeMethodInfoPtr_TrackPush_Private_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, 100664726);
			RegexInterpreter.NativeMethodInfoPtr_TrackPush2_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, 100664727);
			RegexInterpreter.NativeMethodInfoPtr_TrackPush2_Private_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, 100664728);
			RegexInterpreter.NativeMethodInfoPtr_Backtrack_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, 100664729);
			RegexInterpreter.NativeMethodInfoPtr_SetOperator_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, 100664730);
			RegexInterpreter.NativeMethodInfoPtr_TrackPop_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, 100664731);
			RegexInterpreter.NativeMethodInfoPtr_TrackPop_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, 100664732);
			RegexInterpreter.NativeMethodInfoPtr_TrackPeek_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, 100664733);
			RegexInterpreter.NativeMethodInfoPtr_TrackPeek_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, 100664734);
			RegexInterpreter.NativeMethodInfoPtr_StackPush_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, 100664735);
			RegexInterpreter.NativeMethodInfoPtr_StackPush_Private_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, 100664736);
			RegexInterpreter.NativeMethodInfoPtr_StackPop_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, 100664737);
			RegexInterpreter.NativeMethodInfoPtr_StackPop_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, 100664738);
			RegexInterpreter.NativeMethodInfoPtr_StackPeek_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, 100664739);
			RegexInterpreter.NativeMethodInfoPtr_StackPeek_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, 100664740);
			RegexInterpreter.NativeMethodInfoPtr_Operator_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, 100664741);
			RegexInterpreter.NativeMethodInfoPtr_Operand_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, 100664742);
			RegexInterpreter.NativeMethodInfoPtr_Leftchars_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, 100664743);
			RegexInterpreter.NativeMethodInfoPtr_Rightchars_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, 100664744);
			RegexInterpreter.NativeMethodInfoPtr_Bump_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, 100664745);
			RegexInterpreter.NativeMethodInfoPtr_Forwardchars_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, 100664746);
			RegexInterpreter.NativeMethodInfoPtr_Forwardcharnext_Private_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, 100664747);
			RegexInterpreter.NativeMethodInfoPtr_Stringmatch_Private_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, 100664748);
			RegexInterpreter.NativeMethodInfoPtr_Refmatch_Private_Boolean_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, 100664749);
			RegexInterpreter.NativeMethodInfoPtr_Backwardnext_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, 100664750);
			RegexInterpreter.NativeMethodInfoPtr_CharAt_Private_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, 100664751);
			RegexInterpreter.NativeMethodInfoPtr_FindFirstChar_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, 100664752);
			RegexInterpreter.NativeMethodInfoPtr_Go_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexInterpreter>.NativeClassPtr, 100664753);
		}

		// Token: 0x06000C28 RID: 3112 RVA: 0x0003EB78 File Offset: 0x0003CD78
		public RegexInterpreter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06000C29 RID: 3113 RVA: 0x0003EB84 File Offset: 0x0003CD84
		// (set) Token: 0x06000C2A RID: 3114 RVA: 0x0003EBB8 File Offset: 0x0003CDB8
		public unsafe RegexCode _code
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexInterpreter.NativeFieldInfoPtr__code);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RegexCode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexInterpreter.NativeFieldInfoPtr__code), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06000C2B RID: 3115 RVA: 0x0003EBE0 File Offset: 0x0003CDE0
		// (set) Token: 0x06000C2C RID: 3116 RVA: 0x0003EC14 File Offset: 0x0003CE14
		public unsafe CultureInfo _culture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexInterpreter.NativeFieldInfoPtr__culture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexInterpreter.NativeFieldInfoPtr__culture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06000C2D RID: 3117 RVA: 0x0003EC3C File Offset: 0x0003CE3C
		// (set) Token: 0x06000C2E RID: 3118 RVA: 0x0003EC64 File Offset: 0x0003CE64
		public unsafe int _operator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexInterpreter.NativeFieldInfoPtr__operator);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexInterpreter.NativeFieldInfoPtr__operator)) = value;
			}
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06000C2F RID: 3119 RVA: 0x0003EC88 File Offset: 0x0003CE88
		// (set) Token: 0x06000C30 RID: 3120 RVA: 0x0003ECB0 File Offset: 0x0003CEB0
		public unsafe int _codepos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexInterpreter.NativeFieldInfoPtr__codepos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexInterpreter.NativeFieldInfoPtr__codepos)) = value;
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000C31 RID: 3121 RVA: 0x0003ECD4 File Offset: 0x0003CED4
		// (set) Token: 0x06000C32 RID: 3122 RVA: 0x0003ECFC File Offset: 0x0003CEFC
		public unsafe bool _rightToLeft
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexInterpreter.NativeFieldInfoPtr__rightToLeft);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexInterpreter.NativeFieldInfoPtr__rightToLeft)) = value;
			}
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000C33 RID: 3123 RVA: 0x0003ED20 File Offset: 0x0003CF20
		// (set) Token: 0x06000C34 RID: 3124 RVA: 0x0003ED48 File Offset: 0x0003CF48
		public unsafe bool _caseInsensitive
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexInterpreter.NativeFieldInfoPtr__caseInsensitive);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexInterpreter.NativeFieldInfoPtr__caseInsensitive)) = value;
			}
		}

		// Token: 0x04000960 RID: 2400
		private static readonly IntPtr NativeFieldInfoPtr__code;

		// Token: 0x04000961 RID: 2401
		private static readonly IntPtr NativeFieldInfoPtr__culture;

		// Token: 0x04000962 RID: 2402
		private static readonly IntPtr NativeFieldInfoPtr__operator;

		// Token: 0x04000963 RID: 2403
		private static readonly IntPtr NativeFieldInfoPtr__codepos;

		// Token: 0x04000964 RID: 2404
		private static readonly IntPtr NativeFieldInfoPtr__rightToLeft;

		// Token: 0x04000965 RID: 2405
		private static readonly IntPtr NativeFieldInfoPtr__caseInsensitive;

		// Token: 0x04000966 RID: 2406
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RegexCode_CultureInfo_0;

		// Token: 0x04000967 RID: 2407
		private static readonly IntPtr NativeMethodInfoPtr_InitTrackCount_Protected_Virtual_Void_0;

		// Token: 0x04000968 RID: 2408
		private static readonly IntPtr NativeMethodInfoPtr_Advance_Private_Void_Int32_0;

		// Token: 0x04000969 RID: 2409
		private static readonly IntPtr NativeMethodInfoPtr_Goto_Private_Void_Int32_0;

		// Token: 0x0400096A RID: 2410
		private static readonly IntPtr NativeMethodInfoPtr_Textto_Private_Void_Int32_0;

		// Token: 0x0400096B RID: 2411
		private static readonly IntPtr NativeMethodInfoPtr_Trackto_Private_Void_Int32_0;

		// Token: 0x0400096C RID: 2412
		private static readonly IntPtr NativeMethodInfoPtr_Textstart_Private_Int32_0;

		// Token: 0x0400096D RID: 2413
		private static readonly IntPtr NativeMethodInfoPtr_Textpos_Private_Int32_0;

		// Token: 0x0400096E RID: 2414
		private static readonly IntPtr NativeMethodInfoPtr_Trackpos_Private_Int32_0;

		// Token: 0x0400096F RID: 2415
		private static readonly IntPtr NativeMethodInfoPtr_TrackPush_Private_Void_0;

		// Token: 0x04000970 RID: 2416
		private static readonly IntPtr NativeMethodInfoPtr_TrackPush_Private_Void_Int32_0;

		// Token: 0x04000971 RID: 2417
		private static readonly IntPtr NativeMethodInfoPtr_TrackPush_Private_Void_Int32_Int32_0;

		// Token: 0x04000972 RID: 2418
		private static readonly IntPtr NativeMethodInfoPtr_TrackPush_Private_Void_Int32_Int32_Int32_0;

		// Token: 0x04000973 RID: 2419
		private static readonly IntPtr NativeMethodInfoPtr_TrackPush2_Private_Void_Int32_0;

		// Token: 0x04000974 RID: 2420
		private static readonly IntPtr NativeMethodInfoPtr_TrackPush2_Private_Void_Int32_Int32_0;

		// Token: 0x04000975 RID: 2421
		private static readonly IntPtr NativeMethodInfoPtr_Backtrack_Private_Void_0;

		// Token: 0x04000976 RID: 2422
		private static readonly IntPtr NativeMethodInfoPtr_SetOperator_Private_Void_Int32_0;

		// Token: 0x04000977 RID: 2423
		private static readonly IntPtr NativeMethodInfoPtr_TrackPop_Private_Void_0;

		// Token: 0x04000978 RID: 2424
		private static readonly IntPtr NativeMethodInfoPtr_TrackPop_Private_Void_Int32_0;

		// Token: 0x04000979 RID: 2425
		private static readonly IntPtr NativeMethodInfoPtr_TrackPeek_Private_Int32_0;

		// Token: 0x0400097A RID: 2426
		private static readonly IntPtr NativeMethodInfoPtr_TrackPeek_Private_Int32_Int32_0;

		// Token: 0x0400097B RID: 2427
		private static readonly IntPtr NativeMethodInfoPtr_StackPush_Private_Void_Int32_0;

		// Token: 0x0400097C RID: 2428
		private static readonly IntPtr NativeMethodInfoPtr_StackPush_Private_Void_Int32_Int32_0;

		// Token: 0x0400097D RID: 2429
		private static readonly IntPtr NativeMethodInfoPtr_StackPop_Private_Void_0;

		// Token: 0x0400097E RID: 2430
		private static readonly IntPtr NativeMethodInfoPtr_StackPop_Private_Void_Int32_0;

		// Token: 0x0400097F RID: 2431
		private static readonly IntPtr NativeMethodInfoPtr_StackPeek_Private_Int32_0;

		// Token: 0x04000980 RID: 2432
		private static readonly IntPtr NativeMethodInfoPtr_StackPeek_Private_Int32_Int32_0;

		// Token: 0x04000981 RID: 2433
		private static readonly IntPtr NativeMethodInfoPtr_Operator_Private_Int32_0;

		// Token: 0x04000982 RID: 2434
		private static readonly IntPtr NativeMethodInfoPtr_Operand_Private_Int32_Int32_0;

		// Token: 0x04000983 RID: 2435
		private static readonly IntPtr NativeMethodInfoPtr_Leftchars_Private_Int32_0;

		// Token: 0x04000984 RID: 2436
		private static readonly IntPtr NativeMethodInfoPtr_Rightchars_Private_Int32_0;

		// Token: 0x04000985 RID: 2437
		private static readonly IntPtr NativeMethodInfoPtr_Bump_Private_Int32_0;

		// Token: 0x04000986 RID: 2438
		private static readonly IntPtr NativeMethodInfoPtr_Forwardchars_Private_Int32_0;

		// Token: 0x04000987 RID: 2439
		private static readonly IntPtr NativeMethodInfoPtr_Forwardcharnext_Private_Char_0;

		// Token: 0x04000988 RID: 2440
		private static readonly IntPtr NativeMethodInfoPtr_Stringmatch_Private_Boolean_String_0;

		// Token: 0x04000989 RID: 2441
		private static readonly IntPtr NativeMethodInfoPtr_Refmatch_Private_Boolean_Int32_Int32_0;

		// Token: 0x0400098A RID: 2442
		private static readonly IntPtr NativeMethodInfoPtr_Backwardnext_Private_Void_0;

		// Token: 0x0400098B RID: 2443
		private static readonly IntPtr NativeMethodInfoPtr_CharAt_Private_Char_Int32_0;

		// Token: 0x0400098C RID: 2444
		private static readonly IntPtr NativeMethodInfoPtr_FindFirstChar_Protected_Virtual_Boolean_0;

		// Token: 0x0400098D RID: 2445
		private static readonly IntPtr NativeMethodInfoPtr_Go_Protected_Virtual_Void_0;
	}
}

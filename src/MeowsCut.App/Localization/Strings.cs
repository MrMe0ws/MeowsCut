namespace MeowsCut.App.Localization;

/// <summary>
/// Типизированный доступ к строкам из Strings.resx. Написан руками, а не генератором:
/// так строки одинаково доступны из C# и из XAML (через loc:Tr), а добавление языка
/// сводится к новому resx-файлу.
/// </summary>
public static class Strings
{
    public static string AppTitle => Get(nameof(AppTitle));

    public static string EmptyStateTitle => Get(nameof(EmptyStateTitle));

    public static string EmptyStateOr => Get(nameof(EmptyStateOr));

    public static string OpenVideo => Get(nameof(OpenVideo));

    public static string StartupPreparing => Get(nameof(StartupPreparing));

    public static string StartupPreparingHint => Get(nameof(StartupPreparingHint));

    public static string OpenDialogTitle => Get(nameof(OpenDialogTitle));

    public static string FilterVideoFiles => Get(nameof(FilterVideoFiles));

    public static string FieldFadeInHint => Get(nameof(FieldFadeInHint));

    public static string FieldFadeOutHint => Get(nameof(FieldFadeOutHint));

    public static string FieldPitchHint => Get(nameof(FieldPitchHint));

    public static string FieldTrackGainHint => Get(nameof(FieldTrackGainHint));

    public static string FieldSpeedCustomHint => Get(nameof(FieldSpeedCustomHint));

    public static string FieldSpeedHint => Get(nameof(FieldSpeedHint));

    public static string SectionSources => Get(nameof(SectionSources));

    public static string SourceKindVideo => Get(nameof(SourceKindVideo));

    public static string SourceKindAudio => Get(nameof(SourceKindAudio));

    public static string SourceKindImage => Get(nameof(SourceKindImage));

    public static string SourceAddToBoard => Get(nameof(SourceAddToBoard));

    public static string SourceShowInFolder => Get(nameof(SourceShowInFolder));

    public static string FilterMediaFiles => Get(nameof(FilterMediaFiles));

    public static string FilterImageFiles => Get(nameof(FilterImageFiles));

    public static string WindowMinimize => Get(nameof(WindowMinimize));

    public static string WindowMaximize => Get(nameof(WindowMaximize));

    public static string WindowRestore => Get(nameof(WindowRestore));

    public static string WindowClose => Get(nameof(WindowClose));

    public static string MenuFile => Get(nameof(MenuFile));

    public static string MenuEdit => Get(nameof(MenuEdit));

    public static string MenuAddFile => Get(nameof(MenuAddFile));

    public static string MenuAddAudio => Get(nameof(MenuAddAudio));

    public static string MenuOpenProject => Get(nameof(MenuOpenProject));

    public static string MenuSaveProject => Get(nameof(MenuSaveProject));

    public static string MenuSaveProjectAs => Get(nameof(MenuSaveProjectAs));

    public static string MenuExport => Get(nameof(MenuExport));

    public static string MenuCloseFile => Get(nameof(MenuCloseFile));

    public static string MenuSettings => Get(nameof(MenuSettings));

    public static string MenuExit => Get(nameof(MenuExit));

    public static string MenuUndo => Get(nameof(MenuUndo));

    public static string MenuRedo => Get(nameof(MenuRedo));

    public static string MenuSplit => Get(nameof(MenuSplit));

    public static string MenuDuplicate => Get(nameof(MenuDuplicate));

    public static string MenuDelete => Get(nameof(MenuDelete));

    public static string BusyOpeningFile => Get(nameof(BusyOpeningFile));

    public static string BusyAddingFile => Get(nameof(BusyAddingFile));

    public static string BusyOpeningProject => Get(nameof(BusyOpeningProject));

    public static string ProjectSaved => Get(nameof(ProjectSaved));

    public static string ProjectSaveFailed => Get(nameof(ProjectSaveFailed));

    public static string ProjectOpenFailed => Get(nameof(ProjectOpenFailed));

    public static string ProjectOpenedWithProblems => Get(nameof(ProjectOpenedWithProblems));

    public static string OpenProjectTitle => Get(nameof(OpenProjectTitle));

    public static string SaveProjectTitle => Get(nameof(SaveProjectTitle));

    public static string FilterProjectFiles => Get(nameof(FilterProjectFiles));

    public static string FilterAllFiles => Get(nameof(FilterAllFiles));

    public static string RecentFiles => Get(nameof(RecentFiles));

    public static string Close => Get(nameof(Close));

    public static string Settings => Get(nameof(Settings));

    public static string Reading => Get(nameof(Reading));

    public static string SectionFile => Get(nameof(SectionFile));

    public static string SectionVideo => Get(nameof(SectionVideo));

    public static string SectionAudio => Get(nameof(SectionAudio));

    public static string FieldDuration => Get(nameof(FieldDuration));

    public static string FieldSize => Get(nameof(FieldSize));

    public static string FieldContainer => Get(nameof(FieldContainer));

    public static string FieldOverallBitrate => Get(nameof(FieldOverallBitrate));

    public static string FieldResolution => Get(nameof(FieldResolution));

    public static string FieldFrameRate => Get(nameof(FieldFrameRate));

    public static string FieldCodec => Get(nameof(FieldCodec));

    public static string FieldBitrate => Get(nameof(FieldBitrate));

    public static string FieldPixelFormat => Get(nameof(FieldPixelFormat));

    public static string FieldChannels => Get(nameof(FieldChannels));

    public static string FieldSampleRate => Get(nameof(FieldSampleRate));

    public static string NoAudio => Get(nameof(NoAudio));

    public static string Unknown => Get(nameof(Unknown));

    public static string WarningVariableFrameRate => Get(nameof(WarningVariableFrameRate));

    public static string WarningRotated => Get(nameof(WarningRotated));

    public static string FfmpegSearching => Get(nameof(FfmpegSearching));

    public static string FfmpegReady => Get(nameof(FfmpegReady));

    public static string FfmpegNotFoundTitle => Get(nameof(FfmpegNotFoundTitle));

    public static string FfmpegNotFoundMessage => Get(nameof(FfmpegNotFoundMessage));

    public static string FfmpegChooseFolder => Get(nameof(FfmpegChooseFolder));

    public static string FfmpegChooseFolderTitle => Get(nameof(FfmpegChooseFolderTitle));

    public static string ErrorTitle => Get(nameof(ErrorTitle));

    public static string CloseFile => Get(nameof(CloseFile));

    public static string SectionExport => Get(nameof(SectionExport));

    public static string SectionSummary => Get(nameof(SectionSummary));

    public static string FieldContainerFormat => Get(nameof(FieldContainerFormat));

    public static string FieldVideoCodec => Get(nameof(FieldVideoCodec));

    public static string FieldOutputFile => Get(nameof(FieldOutputFile));

    public static string KeepAudio => Get(nameof(KeepAudio));

    public static string FastMode => Get(nameof(FastMode));

    public static string EstimatedSize => Get(nameof(EstimatedSize));

    public static string StartExport => Get(nameof(StartExport));

    public static string CancelExport => Get(nameof(CancelExport));

    public static string Elapsed => Get(nameof(Elapsed));

    public static string Remaining => Get(nameof(Remaining));

    public static string ExportDone => Get(nameof(ExportDone));

    public static string ExportFailed => Get(nameof(ExportFailed));

    public static string OpenResultFile => Get(nameof(OpenResultFile));

    public static string ShowInFolder => Get(nameof(ShowInFolder));

    public static string ExportAgain => Get(nameof(ExportAgain));

    public static string ToolSelectHint => Get(nameof(ToolSelectHint));

    public static string ToolRazorHint => Get(nameof(ToolRazorHint));

    public static string Play => Get(nameof(Play));

    public static string Pause => Get(nameof(Pause));

    public static string OpenResultFolder => Get(nameof(OpenResultFolder));

    public static string SplitHereHint => Get(nameof(SplitHereHint));

    public static string DeleteClipHint => Get(nameof(DeleteClipHint));

    public static string AddFile => Get(nameof(AddFile));

    public static string AddFileHint => Get(nameof(AddFileHint));


    public static string ExportStepTitle => Get(nameof(ExportStepTitle));

    public static string SectionFrame => Get(nameof(SectionFrame));

    public static string SectionFrameHint => Get(nameof(SectionFrameHint));


    public static string AudioTrackDefaultName => Get(nameof(AudioTrackDefaultName));

    public static string AudioTrackNumbered => Get(nameof(AudioTrackNumbered));

    public static string AddSound => Get(nameof(AddSound));

    public static string AddSoundHint => Get(nameof(AddSoundHint));

    public static string AddAudioTrack => Get(nameof(AddAudioTrack));

    public static string AddAudioTrackHint => Get(nameof(AddAudioTrackHint));

    public static string DetachAudio => Get(nameof(DetachAudio));

    public static string DetachAudioHint => Get(nameof(DetachAudioHint));

    public static string SectionSound => Get(nameof(SectionSound));

    public static string FieldPitch => Get(nameof(FieldPitch));

    public static string FieldGain => Get(nameof(FieldGain));

    public static string FieldFadeIn => Get(nameof(FieldFadeIn));

    public static string FieldFadeOut => Get(nameof(FieldFadeOut));

    public static string PitchSemitones => Get(nameof(PitchSemitones));

    public static string TrackMuted => Get(nameof(TrackMuted));

    public static string TrackUnmute => Get(nameof(TrackUnmute));

    public static string RemoveTrack => Get(nameof(RemoveTrack));

    public static string AudioPreviewNote => Get(nameof(AudioPreviewNote));

    public static string FilterAudioFiles => Get(nameof(FilterAudioFiles));

    public static string OpenAudioDialogTitle => Get(nameof(OpenAudioDialogTitle));

    public static string FileHasNoSound => Get(nameof(FileHasNoSound));

    public static string FieldHardware => Get(nameof(FieldHardware));

    public static string HardwareHint => Get(nameof(HardwareHint));

    public static string OpenSubtitleDialogTitle => Get(nameof(OpenSubtitleDialogTitle));

    public static string FilterSubtitleFiles => Get(nameof(FilterSubtitleFiles));

    public static string SectionSubtitles => Get(nameof(SectionSubtitles));

    public static string ChooseSubtitles => Get(nameof(ChooseSubtitles));

    public static string ClearSubtitles => Get(nameof(ClearSubtitles));

    public static string SubtitleModeBurn => Get(nameof(SubtitleModeBurn));

    public static string SubtitleModeEmbed => Get(nameof(SubtitleModeEmbed));

    public static string SubtitleBurnHint => Get(nameof(SubtitleBurnHint));

    public static string ToolSelect => Get(nameof(ToolSelect));

    public static string ToolRazor => Get(nameof(ToolRazor));

    public static string SplitHere => Get(nameof(SplitHere));

    public static string DeleteClip => Get(nameof(DeleteClip));

    public static string Snapping => Get(nameof(Snapping));

    public static string ZoomFit => Get(nameof(ZoomFit));

    public static string SectionClip => Get(nameof(SectionClip));

    public static string NoClipSelected => Get(nameof(NoClipSelected));

    public static string NumberBoxHint => Get(nameof(NumberBoxHint));

    public static string SaveChangesTitle => Get(nameof(SaveChangesTitle));

    public static string SaveChangesMessage => Get(nameof(SaveChangesMessage));

    public static string SaveChangesMessageNew => Get(nameof(SaveChangesMessageNew));

    public static string SaveChangesAccept => Get(nameof(SaveChangesAccept));

    public static string SaveChangesDecline => Get(nameof(SaveChangesDecline));

    public static string SaveChangesCancel => Get(nameof(SaveChangesCancel));

    public static string ProjectStateUnsaved => Get(nameof(ProjectStateUnsaved));

    public static string ProjectStateSaved => Get(nameof(ProjectStateSaved));

    public static string ProjectStateHint => Get(nameof(ProjectStateHint));

    public static string FieldMotion => Get(nameof(FieldMotion));

    public static string FieldMotionHint => Get(nameof(FieldMotionHint));

    public static string FieldMotionOut => Get(nameof(FieldMotionOut));

    public static string FieldMotionOutHint => Get(nameof(FieldMotionOutHint));

    public static string FieldOnTimeline => Get(nameof(FieldOnTimeline));

    public static string FieldInSource => Get(nameof(FieldInSource));

    public static string FieldSpeed => Get(nameof(FieldSpeed));

    public static string ClipAudioEnabled => Get(nameof(ClipAudioEnabled));

    public static string FieldVolume => Get(nameof(FieldVolume));

    public static string PreviewFragment => Get(nameof(PreviewFragment));

    public static string PreviewFragmentRunning => Get(nameof(PreviewFragmentRunning));

    public static string PreviewFragmentEmpty => Get(nameof(PreviewFragmentEmpty));

    public static string PlayerUnavailable => Get(nameof(PlayerUnavailable));

    public static string ProxyPreparing => Get(nameof(ProxyPreparing));

    public static string ProxyPreparingQueue => Get(nameof(ProxyPreparingQueue));

    public static string ProxyPreparingHint => Get(nameof(ProxyPreparingHint));


    public static string FieldQuality => Get(nameof(FieldQuality));

    public static string CrfHint => Get(nameof(CrfHint));

    public static string FieldBitrateKbps => Get(nameof(FieldBitrateKbps));

    public static string FieldTargetSize => Get(nameof(FieldTargetSize));

    public static string TargetSizeHint => Get(nameof(TargetSizeHint));

    public static string FieldAudioCodec => Get(nameof(FieldAudioCodec));

    public static string FieldAudioBitrate => Get(nameof(FieldAudioBitrate));

    public static string FieldMasterVolume => Get(nameof(FieldMasterVolume));

    public static string AdvancedSettings => Get(nameof(AdvancedSettings));

    public static string FieldEncodingSpeed => Get(nameof(FieldEncodingSpeed));

    public static string TwoPass => Get(nameof(TwoPass));

    public static string FieldKeyframeInterval => Get(nameof(FieldKeyframeInterval));


    public static string CodecReplacedNotice => Get(nameof(CodecReplacedNotice));


    public static string SectionPresets => Get(nameof(SectionPresets));

    public static string ApplyPreset => Get(nameof(ApplyPreset));

    public static string DurationFitLabel => Get(nameof(DurationFitLabel));

    public static string PresetChanges => Get(nameof(PresetChanges));

    public static string PresetViolations => Get(nameof(PresetViolations));

    public static string FixViolations => Get(nameof(FixViolations));

    public static string FieldZoom => Get(nameof(FieldZoom));

    public static string FieldOffsetX => Get(nameof(FieldOffsetX));

    public static string FieldOffsetY => Get(nameof(FieldOffsetY));

    public static string ResetTransform => Get(nameof(ResetTransform));


    public static string ErrorDetails => Get(nameof(ErrorDetails));

    public static string CopyDetails => Get(nameof(CopyDetails));

    public static string OpenLogs => Get(nameof(OpenLogs));

    public static string SectionOutput => Get(nameof(SectionOutput));

    public static string SectionMaintenance => Get(nameof(SectionMaintenance));

    public static string OutputFolderTitle => Get(nameof(OutputFolderTitle));

    public static string OutputFolderHint => Get(nameof(OutputFolderHint));

    public static string FfmpegPathHint => Get(nameof(FfmpegPathHint));

    public static string NameTemplate => Get(nameof(NameTemplate));

    public static string NameTemplateHint => Get(nameof(NameTemplateHint));

    public static string FieldTheme => Get(nameof(FieldTheme));

    public static string ThemeDark => Get(nameof(ThemeDark));

    public static string ThemeLight => Get(nameof(ThemeLight));

    public static string ThemeSystem => Get(nameof(ThemeSystem));

    public static string ThemeHint => Get(nameof(ThemeHint));

    public static string VerboseLogging => Get(nameof(VerboseLogging));

    public static string SaveSettings => Get(nameof(SaveSettings));

    public static string SettingsSaved => Get(nameof(SettingsSaved));

    public static string PresetsReloaded => Get(nameof(PresetsReloaded));

    public static string CacheCleared => Get(nameof(CacheCleared));

    public static string OpenPresetsFolder => Get(nameof(OpenPresetsFolder));

    public static string ReloadPresets => Get(nameof(ReloadPresets));

    public static string ClearCache => Get(nameof(ClearCache));

    public static string ClipFadeIn => Get(nameof(ClipFadeIn));

    public static string ClipFadeOut => Get(nameof(ClipFadeOut));

    public static string ClipFadeInHint => Get(nameof(ClipFadeInHint));

    public static string ClipFadeOutHint => Get(nameof(ClipFadeOutHint));

    public static string ClipFadesClear => Get(nameof(ClipFadesClear));

    public static string FieldRotation => Get(nameof(FieldRotation));

    public static string RotateLeft => Get(nameof(RotateLeft));

    public static string RotateRight => Get(nameof(RotateRight));

    public static string RotateHalfTurn => Get(nameof(RotateHalfTurn));

    public static string ExportScope => Get(nameof(ExportScope));

    public static string ExportScopeWhole => Get(nameof(ExportScopeWhole));

    public static string ExportScopeSelection => Get(nameof(ExportScopeSelection));

    public static string ExportScopeSelectionHint => Get(nameof(ExportScopeSelectionHint));

    public static string ExportScopeEmpty => Get(nameof(ExportScopeEmpty));

    public static string ExportAudioOnlyNotice => Get(nameof(ExportAudioOnlyNotice));

    public static string FieldNormalizeLoudness => Get(nameof(FieldNormalizeLoudness));

    public static string FieldNormalizeLoudnessHint => Get(nameof(FieldNormalizeLoudnessHint));

    public static string SectionFade => Get(nameof(SectionFade));

    public static string SectionTrack => Get(nameof(SectionTrack));

    public static string FieldSequenceFormat => Get(nameof(FieldSequenceFormat));

    public static string FieldSequenceFormatHint => Get(nameof(FieldSequenceFormatHint));

    public static string FieldFillFrame => Get(nameof(FieldFillFrame));

    public static string FieldFillFrameHint => Get(nameof(FieldFillFrameHint));

    public static string RecoverTitle => Get(nameof(RecoverTitle));

    public static string RecoverMessage => Get(nameof(RecoverMessage));

    public static string RecoverMessageNamed => Get(nameof(RecoverMessageNamed));

    public static string RecoverAccept => Get(nameof(RecoverAccept));

    public static string RecoverDecline => Get(nameof(RecoverDecline));

    public static string SectionTitle => Get(nameof(SectionTitle));

    public static string FieldTitleStart => Get(nameof(FieldTitleStart));

    public static string FieldTitleDuration => Get(nameof(FieldTitleDuration));

    public static string FieldTitlePlace => Get(nameof(FieldTitlePlace));

    public static string FieldTitleSize => Get(nameof(FieldTitleSize));

    public static string FieldTitleSizeHint => Get(nameof(FieldTitleSizeHint));

    public static string FieldTitleColor => Get(nameof(FieldTitleColor));

    public static string FieldTitleBackdrop => Get(nameof(FieldTitleBackdrop));

    public static string FieldTitleBackdropHint => Get(nameof(FieldTitleBackdropHint));

    public static string RemoveTitle => Get(nameof(RemoveTitle));

    public static string AddTitle => Get(nameof(AddTitle));

    public static string AddTitleHint => Get(nameof(AddTitleHint));

    public static string NewTitleText => Get(nameof(NewTitleText));

    public static string RemoveSilence => Get(nameof(RemoveSilence));

    public static string RemoveSilenceTitle => Get(nameof(RemoveSilenceTitle));

    public static string RemoveSilenceHint => Get(nameof(RemoveSilenceHint));

    public static string RemoveSilenceAccept => Get(nameof(RemoveSilenceAccept));

    public static string FieldSilenceThreshold => Get(nameof(FieldSilenceThreshold));

    public static string FieldSilenceThresholdHint => Get(nameof(FieldSilenceThresholdHint));

    public static string FieldSilenceMinimum => Get(nameof(FieldSilenceMinimum));

    public static string FieldSilenceMinimumHint => Get(nameof(FieldSilenceMinimumHint));

    public static string FieldSilencePadding => Get(nameof(FieldSilencePadding));

    public static string FieldSilencePaddingHint => Get(nameof(FieldSilencePaddingHint));

    public static string BusySilenceSearch => Get(nameof(BusySilenceSearch));

    public static string SilenceNothingFound => Get(nameof(SilenceNothingFound));

    public static string SilenceRemoved => Get(nameof(SilenceRemoved));

    public static string Cancel => Get(nameof(Cancel));

    public static string Voiceover => Get(nameof(Voiceover));

    public static string VoiceoverTrackName => Get(nameof(VoiceoverTrackName));

    public static string VoiceoverTrackNumbered => Get(nameof(VoiceoverTrackNumbered));

    public static string BusyAddingRecording => Get(nameof(BusyAddingRecording));

    public static string VoiceoverStarting => Get(nameof(VoiceoverStarting));

    public static string VoiceoverRecordingHint => Get(nameof(VoiceoverRecordingHint));

    public static string VoiceoverSaving => Get(nameof(VoiceoverSaving));

    public static string VoiceoverSilent => Get(nameof(VoiceoverSilent));

    public static string VoiceoverPastEnd => Get(nameof(VoiceoverPastEnd));

    public static string VoiceoverTooShort => Get(nameof(VoiceoverTooShort));

    public static string RecordingsFolderName => Get(nameof(RecordingsFolderName));

    public static string RecordingFileName => Get(nameof(RecordingFileName));

    public static string MicrophoneDefault => Get(nameof(MicrophoneDefault));

    public static string MicrophoneDefaultSuffix => Get(nameof(MicrophoneDefaultSuffix));

    public static string ClipFit => Get(nameof(ClipFit));

    public static string ClipFitHint => Get(nameof(ClipFitHint));

    public static string ClipFitProject => Get(nameof(ClipFitProject));

    public static string ClipFitContain => Get(nameof(ClipFitContain));

    public static string ClipFitCover => Get(nameof(ClipFitCover));

    public static string VoiceoverCleaning => Get(nameof(VoiceoverCleaning));

    public static string VoiceoverDenoiseFailed => Get(nameof(VoiceoverDenoiseFailed));

    public static string RecordingCleanSuffix => Get(nameof(RecordingCleanSuffix));
    public static string SourceBadgeImage => Get(nameof(SourceBadgeImage));
    public static string InspectorManySelected => Get(nameof(InspectorManySelected));
    public static string TrackVideo => Get(nameof(TrackVideo));
    public static string TrackTitles => Get(nameof(TrackTitles));
    public static string CtxSpeed => Get(nameof(CtxSpeed));
    public static string CtxVolume => Get(nameof(CtxVolume));
    public static string CtxFadeIn => Get(nameof(CtxFadeIn));
    public static string CtxFadeOut => Get(nameof(CtxFadeOut));
    public static string CtxFit => Get(nameof(CtxFit));
    public static string CtxRotate => Get(nameof(CtxRotate));
    public static string CtxZoom => Get(nameof(CtxZoom));
    public static string CtxPosition => Get(nameof(CtxPosition));
    public static string CtxMotion => Get(nameof(CtxMotion));
    public static string CtxPitch => Get(nameof(CtxPitch));
    public static string CtxTrackGain => Get(nameof(CtxTrackGain));
    public static string CtxTitleText => Get(nameof(CtxTitleText));
    public static string CtxTitleDuration => Get(nameof(CtxTitleDuration));
    public static string CtxTitleSize => Get(nameof(CtxTitleSize));
    public static string CtxTitlePlace => Get(nameof(CtxTitlePlace));
    public static string CtxTitleColor => Get(nameof(CtxTitleColor));
    public static string CtxSplit => Get(nameof(CtxSplit));
    public static string CtxDuplicate => Get(nameof(CtxDuplicate));
    public static string CtxDelete => Get(nameof(CtxDelete));
    public static string CtxDetachAudio => Get(nameof(CtxDetachAudio));
    public static string CtxResetFrame => Get(nameof(CtxResetFrame));
    public static string CtxClearFades => Get(nameof(CtxClearFades));
    public static string ExportTargetTitle => Get(nameof(ExportTargetTitle));
    public static string TrackHeaderHint => Get(nameof(TrackHeaderHint));
    public static string CtxSplitHere => Get(nameof(CtxSplitHere));
    public static string CtxTrackMute => Get(nameof(CtxTrackMute));
    public static string AboutVersion => Get(nameof(AboutVersion));
    public static string AboutComponents => Get(nameof(AboutComponents));
    public static string AboutFfmpegMissing => Get(nameof(AboutFfmpegMissing));


































    private static string Get(string key) => LocalizationManager.Get(key);
}
